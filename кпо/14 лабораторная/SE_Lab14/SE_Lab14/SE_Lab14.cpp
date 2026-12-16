#include "stdafx.h"
#include <iostream>
#include <locale>
#include <cwchar>

#include "Error.h"   // обработка ошибок
#include "Parm.h"    // обработка параметров
#include "Log.h"     // работа с протоколом
#include "In.h"      // ввод исходного файла

int _tmain(int argc, _TCHAR* argv[])
{
    setlocale(LC_ALL, "rus");
    Log::LOG log = Log::INITLOG;
    try
    {
        Parm::PARM parm = Parm::getparm(argc, argv);      // обработка параметров

        log = Log::getlog(parm.log);                      // создание журнала
        Log::WriteLog(log);
        Log::WriteParm(log, parm);

        In::IN in = In::getin(parm.in);                    // ввод исходного кода
        Log::WriteIn(log, in);

        Log::Close(log);
    }
    catch (Error::ERROR e)
    {
        Log::WriteError(log, e);                            // запись ошибки в протокол
        Log::Close(log);                                     // или на консоль, если протокол не создан
    }
    return 0;
};
//cd /d "E:\пи\2 курс\кпо\14 лабораторная\SE_Lab14\Debug"
//SE_Lab14.exe -in:in.txt -out:out.txt -log:log.txt