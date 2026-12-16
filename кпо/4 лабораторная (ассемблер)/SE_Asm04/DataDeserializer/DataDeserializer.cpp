#include <iostream>
#include <fstream>
using namespace std;

int main() 
{
    setlocale(LC_CTYPE, "Rus");
    ifstream f("data.bin", ios::binary);
    if (!f)
    {
        cout << "Нет файла data.bin" << endl;
        return 1;
    }

    ofstream a("data.asm");
    a << ".586\n.model flat, stdcall\n.stack 4096\n\n";
    a << "includelib kernel32.lib\nExitProcess PROTO, dwExitCode:DWORD\n\n.data\n";

    char type;
    int value, nl = 0, nu = 0;
    while (f.read(&type, 1)) 
    {
        value = 0;                                  
        if (type == 0x01) 
        {                         
            f.read((char*)&value, 4);
            nl++;
            a << "long" << nl << "_type  BYTE   01h\n";
            a << "long" << nl << "_val   SDWORD " << value << "\n";
            cout << "long " << nl << " = " << value << endl;
        }
        else 
        {                                      
            f.read((char*)&value, 1);
            nu++;
            a << "ubyte" << nu << "_type BYTE   02h\n";
            a << "ubyte" << nu << "_val  BYTE   " << value << "\n";
            cout << "unsigned byte " << nu << " = " << value << endl;
        }
    }

    a << "\n.code\nmain PROC\n";
    for (int k = 1; k <= nl; k++) a << "    mov eax, long" << k << "_val\n";
    for (int k = 1; k <= nu; k++) a << "    movzx ebx, ubyte" << k << "_val\n";
    a << "\tinvoke ExitProcess, 0\nmain ENDP\nEND main\n";

    cout << "Создан data.asm" << endl;
    return 0;
}