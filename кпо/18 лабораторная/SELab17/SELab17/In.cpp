#include "stdafx.h"
#include "In.h"
#include "Error.h"
#include <fstream>

namespace In
{
    static bool issep(unsigned char c)
    {
        switch (c)
        {
        case ';': case '{': case '}': case '(': case ')': case ',':
        case '+': case '-': case '*': case '/': case '=': case '|':
            return true;
        }
        return false;
    }

    static void put(IN& in, int& pos, unsigned char c)
    {
        if (pos >= IN_MAX_LEN_TEXT - 1)
            throw ERROR_THROW(114);
        in.text[pos++] = c;
    }

    IN getin(wchar_t infile[])
    {
        IN in = { 0, 0, 0, new unsigned char[IN_MAX_LEN_TEXT], IN_CODE_TABLE };

        char filename[1024];
        wcstombs(filename, infile, sizeof(filename));

        std::ifstream fin(filename, std::ios::binary);
        if (!fin.is_open())
            throw ERROR_THROW(110);

        int line = 1, col = 1, pos = 0;
        int litLine = 0, litCol = 0;
        bool lit = false;
        char ch;

        while (fin.get(ch))
        {
            unsigned char uch = (unsigned char)ch;
            int value = in.code[uch];

            if (value == IN::F)
                throw ERROR_THROW_IN(111, line, col);

            if (lit && uch == (unsigned char)IN_CODE_ENDL)
                throw ERROR_THROW_IN(113, litLine, litCol);

            if (value == IN::I)
            {
                in.ignor++;
            }
            else
            {
                unsigned char c = (value == IN::T) ? uch : (unsigned char)value;

                if (!lit && c == ' ')
                {
                    if (pos == 0 || in.text[pos - 1] == ' ' || issep(in.text[pos - 1]))
                        in.ignor++;
                    else
                        put(in, pos, c);
                }
                else if (!lit && c == '|' && (pos == 0 || in.text[pos - 1] == '|'))
                {
                    in.ignor++;
                }
                else
                {
                    if (!lit && issep(c) && pos > 0 && in.text[pos - 1] == ' ')
                    {
                        pos--;
                        in.ignor++;
                    }
                    put(in, pos, c);
                    if (c == '\'')
                    {
                        lit = !lit;
                        if (lit)
                        {
                            litLine = line;
                            litCol = col;
                        }
                    }
                }
            }

            if (uch == (unsigned char)IN_CODE_ENDL)
            {
                line++;
                col = 1;
                in.lines++;
            }
            else
            {
                col++;
            }
        }

        if (lit)
            throw ERROR_THROW_IN(113, litLine, litCol);

        in.text[pos] = '\0';
        in.size = pos;

        fin.close();
        return in;
    }
};