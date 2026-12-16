#include "stdafx.h"
#include "In.h"
#include "Error.h"
#include <fstream>

namespace In
{
    IN getin(wchar_t infile[])
    {
        IN in = { 0, 0, 0, new unsigned char[IN_MAX_LEN_TEXT], IN_CODE_TABLE };

        char filename[1024];
        wcstombs(filename, infile, sizeof(filename));

        std::ifstream fin(filename, std::ios::binary);
        if (!fin.is_open())
            throw ERROR_THROW(110);

        int line = 0, col = 0, pos = 0;
        char ch;

        while (fin.get(ch))
        {
            unsigned char uch = (unsigned char)ch;
            int value = in.code[uch];

            if (value == IN::F)
                throw ERROR_THROW_IN(111, line, col);

            if (value == IN::I)
            {
                in.ignor++;
            }
            else
            {
                in.text[pos++] = (value == IN::T) ? uch : (unsigned char)value;
            }

            if (uch == (unsigned char)IN_CODE_ENDL)
            {
                line++;
                col = 0;
                in.lines++;
            }
            else
            {
                col++;
            }
        }

        in.text[pos] = '\0';
        in.size = pos;

        fin.close();
        return in;
    }
};