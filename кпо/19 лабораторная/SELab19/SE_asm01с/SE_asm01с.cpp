#include <iostream>

extern "C" 
{
    int __stdcall getmin(const int* values, int count);
    int __stdcall getmax(const int* values, int count);
}

int main()
{
    const int count = 10;
    const int values[count] = { 7, -12, 4, 9, 0, 3, -2, 5, 8, 1 };

    const int minimum = getmin(values, count);
    const int maximum = getmax(values, count);

    std::cout << "getmax + getmin = " << maximum + minimum << '\n';
    return 0;
}