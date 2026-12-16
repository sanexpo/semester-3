#include <iostream>
using namespace std;
void hanoi(int i, int k, int n);

int main()
{
    setlocale(LC_CTYPE, "Russian");
    int i = 0, k = 0, n = 0;
    cout << "Введите n - колличество дисков:\n";
    cin >> n;
    cout << "Введите i - начальный стержень:\n";
    cin >> i;
    cout << "Введите k - конечный стержень:\n";
    cin >> k;
    if ((k > 3 || k < 1) || (i > 3 || i < 1) || (i == k) || (n > 10))
    {
        cout << "Ошибка ввода" << endl;
    }
    else
    { 
    cout << "Последовательность перекладывания дисков:\n";
    hanoi(i, k, n);
    }
}

void hanoi(int i, int k, int n)
{
    if (n == 1) cout << "Переместить диск 1 с " << i << " стержня на " << k << " стержень\n";
    else
    {
        int support = 6 - i - k;
        hanoi(i, support, n - 1);
        cout << "Переместить диск " << n << " с " << i << " стержня на " << k << " стержень" << endl;
        hanoi(support, k, n - 1);
    }
}