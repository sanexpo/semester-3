#include "stdafx.h"
#include "Log.h"
#include <cstdarg>
#include <cstdio>
#include <ctime>
#include <iostream>
#include <string>

namespace Log
{
    LOG getlog(wchar_t logfile[])
    {
        LOG log;
        wcscpy_s(log.logfile, PARM_MAX_SIZE, logfile);

        char filename[1024];
        wcstombs(filename, logfile, sizeof(filename));

        log.stream = new std::ofstream(filename);
        if (!log.stream->is_open())
        {
            delete log.stream;
            log.stream = NULL;
            throw ERROR_THROW(112);
        }
        return log;
    }

    void WriteLine(LOG log, char* c, ...)
    {
        if (log.stream == NULL || !log.stream->is_open()) return;

        std::string result;
        va_list args;
        va_start(args, c);
        char* cur = c;
        while (cur != NULL && cur[0] != '\0')
        {
            result += cur;
            cur = va_arg(args, char*);
        }
        va_end(args);
        (*log.stream) << result << std::endl;
    }

    void WriteLine(LOG log, wchar_t* c, ...)
    {
        if (log.stream == NULL || !log.stream->is_open()) return;

        std::wstring wresult;
        va_list args;
        va_start(args, c);
        wchar_t* cur = c;
        while (cur != NULL && cur[0] != L'\0')
        {
            wresult += cur;
            cur = va_arg(args, wchar_t*);
        }
        va_end(args);

        char buf[2048];
        wcstombs(buf, wresult.c_str(), sizeof(buf));
        (*log.stream) << buf << std::endl;
    }

    void WriteLog(LOG log)
    {
        if (log.stream == NULL || !log.stream->is_open()) return;

        time_t now = time(NULL);
        tm t;
        localtime_s(&t, &now);
        char buf[64];
        strftime(buf, sizeof(buf), "%d.%m.%Y %H:%M:%S", &t);

        (*log.stream) << "---- Протокол ------ " << buf << " -----------------" << std::endl;
    }

    void WriteParm(LOG log, Parm::PARM parm)
    {
        if (log.stream == NULL || !log.stream->is_open()) return;

        char in[1024], out[1024], logf[1024];
        wcstombs(in, parm.in, sizeof(in));
        wcstombs(out, parm.out, sizeof(out));
        wcstombs(logf, parm.log, sizeof(logf));

        (*log.stream) << "---- Параметры ------" << std::endl;
        (*log.stream) << "-log: " << logf << std::endl;
        (*log.stream) << "-out: " << out << std::endl;
        (*log.stream) << "-in: " << in << std::endl;
    }

    void WriteIn(LOG log, In::IN in)
    {
        if (log.stream == NULL || !log.stream->is_open()) return;

        (*log.stream) << "---- Исходные данные ------" << std::endl;
        (*log.stream) << "Количество символов: " << in.size << std::endl;
        (*log.stream) << "Проигнорировано    : " << in.ignor << std::endl;
        (*log.stream) << "Количество строк    : " << in.lines << std::endl;
    }

    void WriteError(LOG log, Error::ERROR error)
    {
        char buf[512];
        if (error.inext.line >= 0)
            sprintf_s(buf, sizeof(buf), "Ошибка %d: %s, строка %d,позиция %d",
                error.id, error.message, error.inext.line, error.inext.col);
        else
            sprintf_s(buf, sizeof(buf), "Ошибка %d: %s", error.id, error.message);

        if (log.stream != NULL && log.stream->is_open())
            (*log.stream) << buf << std::endl;
        else
            std::cout << buf << std::endl;
    }

    void Close(LOG log)
    {
        if (log.stream != NULL)
        {
            log.stream->close();
            delete log.stream;
        }
    }
};