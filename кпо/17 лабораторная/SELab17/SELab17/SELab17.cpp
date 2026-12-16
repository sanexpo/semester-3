#include "stdafx.h"
#include <iostream>
#include <locale>
#include <cwchar>

#include "Error.h"
#include "Parm.h"
#include "Log.h"
#include "In.h"
#include "Out.h"
#include "LT.h"
#include "IT.h"
#include "Lex.h"

int _tmain(int argc, _TCHAR* argv[])
{
    setlocale(LC_CTYPE, "Russian");
    Log::LOG log = Log::INITLOG;
    Parm::PARM parm;
    bool parmOk = false;
    LT::LexTable lextable = { 0, 0, NULL };
    IT::IdTable idtable = { 0, 0, NULL };

    try
    {
        parm = Parm::getparm(argc, argv);
        parmOk = true;

        log = Log::getlog(parm.log);
        Log::WriteLog(log);
        Log::WriteParm(log, parm);

        In::IN in = In::getin(parm.in);
        Log::WriteIn(log, in);

        lextable = LT::Create(LT_MAXSIZE);
        idtable = IT::Create(TI_MAXSIZE);
        Lexer::Run(lextable, idtable, in, parm);
        Log::WriteLexTable(log, lextable);
        Log::WriteIdTable(log, idtable);

        Out::writeout(parm.out, in);

        delete[] in.text;
        LT::Delete(lextable);
        IT::Delete(idtable);
        Log::Close(log);
    }
    catch (Error::ERROR e)
    {
        Log::WriteError(log, e);

        if (parmOk)
            Out::writeouterror(parm.out, e);

        LT::Delete(lextable);
        IT::Delete(idtable);
        Log::Close(log);
    }

    system("pause");
    return 0;
};