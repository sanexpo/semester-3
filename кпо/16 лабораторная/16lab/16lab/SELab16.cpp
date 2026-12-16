#include "FST.h"
#include <tchar.h>
#include <locale.h>
#include <iostream>

int _tmain(int argc, TCHAR* argv[])
{
    setlocale(LC_ALL, "rus");

    char str1[] = "proc  end";
    char str2[] = "proc   end";
    char str3[] = "proc start(cos()+sin(x)) end";
    char str4[] = "proc start(cos(y)+sin(x)) wwend";
    char str5[] = "proc start(cos(yy)+sin(xx)) end";
    char str6[] = "proc  start(cos(yyy)+sin(xxx)) end";
    char str7[] = "proc start(cos()+sin(x))start(cos(yy)+sin(xxx))  wwwend";
    char str8[] = "proc start(cos(y)+sin(x))";     
    char str9[] = "procXend";                      

    char* chains[] = { str1, str2, str3, str4, str5, str6, str7, str8, str9 };

    for (int i = 0; i < sizeof(chains) / sizeof(char*); i++)
    {
        FST::FST fst(chains[i], 30,
            FST::NODE(1, FST::RELATION('p', 1)),
            FST::NODE(1, FST::RELATION('r', 2)),
            FST::NODE(1, FST::RELATION('o', 3)),
            FST::NODE(1, FST::RELATION('c', 4)),
            FST::NODE(1, FST::RELATION(' ', 5)),
            FST::NODE(3, FST::RELATION(' ', 5), FST::RELATION(' ', 7), FST::RELATION('s', 6)),
            FST::NODE(1, FST::RELATION('t', 8)),
            FST::NODE(2, FST::RELATION(' ', 7), FST::RELATION('w', 28)),                 
            FST::NODE(1, FST::RELATION('a', 9)),
            FST::NODE(1, FST::RELATION('r', 10)),
            FST::NODE(1, FST::RELATION('t', 11)),
            FST::NODE(1, FST::RELATION('(', 12)),
            FST::NODE(1, FST::RELATION('c', 13)),
            FST::NODE(1, FST::RELATION('o', 14)),
            FST::NODE(1, FST::RELATION('s', 15)),
            FST::NODE(1, FST::RELATION('(', 16)),
            FST::NODE(2, FST::RELATION('y', 16), FST::RELATION(')', 17)),
            FST::NODE(1, FST::RELATION('+', 18)),
            FST::NODE(1, FST::RELATION('s', 19)),
            FST::NODE(1, FST::RELATION('i', 20)),
            FST::NODE(1, FST::RELATION('n', 21)),
            FST::NODE(1, FST::RELATION('(', 22)),
            FST::NODE(1, FST::RELATION('x', 23)),
            FST::NODE(2, FST::RELATION('x', 23), FST::RELATION(')', 24)),
            FST::NODE(1, FST::RELATION(')', 25)),
            FST::NODE(2, FST::RELATION('s', 6), FST::RELATION(' ', 7)),
            FST::NODE(1, FST::RELATION('n', 27)),
            FST::NODE(1, FST::RELATION('d', 29)),    
            FST::NODE(2, FST::RELATION('w', 28), FST::RELATION('e', 26)),   
            FST::NODE()                                                                     
        );

        bool result = FST::execute(fst);

        if (result)
            std::cout << "Цепочка \"" << fst.string << "\" распознана" << std::endl;
        else
            std::cout << "Цепочка \"" << fst.string << "\" не распознана" << std::endl;
    }

    system("pause");
    return 0;
}