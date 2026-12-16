#include "stdafx.h"
#include "Out.h"
#include <fstream>

namespace Out
{
    void writeout(wchar_t outfile[], In::IN in)
    {
        char filename[1024];
        wcstombs(filename, outfile, sizeof(filename));

        std::ofstream fout(filename, std::ios::binary);
        if (!fout.is_open())
            throw ERROR_THROW(115);

        fout.write((char*)in.text, in.size);
        fout.close();
    }

    void writeouterror(wchar_t outfile[], Error::ERROR error)
    {
        char filename[1024];
        wcstombs(filename, outfile, sizeof(filename));

        std::ofstream fout(filename, std::ios::binary);
        if (!fout.is_open())
            return;

        if (error.inext.line >= 0)
            fout << "Ошибка в строке " << error.inext.line
            << ", позиция " << error.inext.col << std::endl;
        else
            fout << "Ошибка: " << error.message << std::endl;

        fout.close();
    }
};