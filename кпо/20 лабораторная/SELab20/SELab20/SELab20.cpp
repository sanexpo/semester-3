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
#include "MFST.h"
#include "PolishNotation.h"

extern "C" __declspec(dllimport) int __stdcall SetConsoleOutputCP(unsigned int wCodePageID);

int _tmain(int argc, _TCHAR* argv[])
{
    SetConsoleOutputCP(1251);
    setlocale(LC_CTYPE, "Russian");
    Log::LOG log = Log::INITLOG;
    Parm::PARM parm;
    bool parmOk = false;
    LEX::LEX lex;

    try
    {
        parm = Parm::getparm(argc, argv);
        parmOk = true;

        log = Log::getlog(parm.log);
        Log::WriteLog(log);
        Log::WriteParm(log, parm);

        In::IN in = In::getin(parm.in);
        Log::WriteIn(log, in);

        lex.lextable = LT::Create(LT_MAXSIZE);
        lex.idtable = IT::Create(TI_MAXSIZE);
        Lexer::Run(lex.lextable, lex.idtable, in, parm);
        Log::WriteLexTable(log, lex.lextable);
        Log::WriteIdTable(log, lex.idtable);

        Out::writeout(parm.out, in);

        LT::Entry end;
        end.lexema[0] = '$';
        end.sn = lex.lextable.size > 0 ? lex.lextable.table[lex.lextable.size - 1].sn + 1 : 1;
        end.idxTI = (int)LT_TI_NULLIDX;
        LT::Add(lex.lextable, end);

        MFST_TRACE_START
            MFST::Mfst mfst(lex, GRB::getGreibach());
        if (mfst.start())
        {
            mfst.savededucation();
            mfst.printrules();

            std::cout << "\nPOLIZ\n";
            for (int position : FindExpressions(lex.lextable))
            {
                if (!PolishNotation(position, lex.lextable, lex.idtable))
                    std::cout << "PolishNotation failed at " << position << '\n';
            }
            PrintLexTable(lex.lextable);
        }

        delete[] in.text;
        LT::Delete(lex.lextable);
        IT::Delete(lex.idtable);
        Log::Close(log);
    }
    catch (Error::ERROR e)
    {
        Log::WriteError(log, e);

        if (parmOk)
            Out::writeouterror(parm.out, e);

        LT::Delete(lex.lextable);
        IT::Delete(lex.idtable);
        Log::Close(log);
    }

    system("pause");
    return 0;
};
