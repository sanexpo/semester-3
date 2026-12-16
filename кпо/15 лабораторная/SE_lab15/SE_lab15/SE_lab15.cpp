#include "stdafx.h"
#include <iostream>
#include <locale>
#include <cwchar>

#include "Error.h"   
#include "Parm.h"    
#include "Log.h"    
#include "In.h"      
#include "Out.h"     

int _tmain(int argc, _TCHAR* argv[])
{
    Log::LOG log = Log::INITLOG;
    Parm::PARM parm;
    bool parmOk = false;

    try
    {
        parm = Parm::getparm(argc, argv);      
        parmOk = true;

        log = Log::getlog(parm.log);           
        Log::WriteLog(log);
        Log::WriteParm(log, parm);

        In::IN in = In::getin(parm.in);         
        Log::WriteIn(log, in);

        Out::writeout(parm.out, in);             

        delete[] in.text;
        Log::Close(log);
    }
    catch (Error::ERROR e)
    {
        Log::WriteError(log, e);                

        if (parmOk)
            Out::writeouterror(parm.out, e);      

        Log::Close(log);
    }

    system("pause");
    return 0;
};
//cd /d "E:\пи\2 курс\кпо\15 лабораторная\SE_lab15\Debug"
//SE_lab15.exe -in:in.txt -out:out.txt -log:log.txt