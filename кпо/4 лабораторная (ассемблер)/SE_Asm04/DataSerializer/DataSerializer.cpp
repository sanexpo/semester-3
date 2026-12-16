#include <iostream>
#include <fstream>
using namespace std;

void writeCell(ofstream& f, char type, int value, int size) 
{
    f.write(&type, 1);
    f.write((char*)&value, size);      
}

int main() 
{
    setlocale(LC_CTYPE, "Russian");
    long l[4] = { 4, 6475, 236564728, -3428908};
    unsigned char u[3] = { 3, 43, 215 };

    ofstream f("data.bin", ios::binary);
    for (int k = 0; k < 4; k++) 
        writeCell(f, 0x01, l[k], 4);   
    for (int k = 0; k < 3; k++) 
        writeCell(f, 0x02, u[k], 1);   

    cout << "Записано в data.bin" << endl;
    return 0;
}