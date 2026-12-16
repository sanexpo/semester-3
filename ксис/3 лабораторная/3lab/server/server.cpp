#include <winsock2.h>
#include <ws2tcpip.h>
#include <windows.h>
#include <iostream>
#include <cstring>
#include <cstdio>                     
#pragma comment(lib, "ws2_32.lib")
using namespace std;

struct Item {
    const char* country;   
    const char* firm;      
    const char* name;      
    int qty;       
};

static const Item items[] = {
  { "Germany", "Bosch",     "Drill",      40  },
  { "China",   "Xiaomi",    "Kettle",     120 },
  { "Japan",   "Sony",      "Headphones", 75  },
  { "Germany", "Siemens",   "Kettle",     30  },
  { "Italy",   "Ariston",   "Boiler",     15  },
  { "China",   "Haier",     "Drill",      60  },
  { "Japan",   "Panasonic", "Microwave",  25  }
};
static const int ITEMS_COUNT = sizeof(items) / sizeof(items[0]);

DWORD WINAPI ThreadFunc(LPVOID param) {
    SOCKET s2 = *(SOCKET*)param;
    delete (SOCKET*)param;

    char buf[100], buf1[100];
    int n;

    while ((n = recv(s2, buf, sizeof(buf) - 1, 0)) > 0) 
    {
        buf[n] = '\0';        
        int total = 0;
        bool found = false;
        for (int i = 0; i < ITEMS_COUNT; i++) 
        {
            if (strcmp(buf, items[i].name) == 0) 
            {
                total += items[i].qty;
                found = true;
            }
        }

        if (found)
            snprintf(buf1, sizeof(buf1), "%d", total);
        else
            snprintf(buf1, sizeof(buf1), "Not found");

        cout << buf << endl;
        Sleep(5000);
        send(s2, buf1, (int)strlen(buf1), 0);  
    }

    closesocket(s2);
    return 0;
}

int main()
{
    WSADATA wsaData;
    if (WSAStartup(MAKEWORD(2, 2), &wsaData) != 0) return 1;

    SOCKET s = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);
    if (s == INVALID_SOCKET) { WSACleanup(); return 1; }

    sockaddr_in local_addr;
    memset(&local_addr, 0, sizeof(local_addr));
    local_addr.sin_family = AF_INET;
    local_addr.sin_port = htons(1280);
    local_addr.sin_addr.s_addr = htonl(INADDR_ANY);

    if (bind(s, (sockaddr*)&local_addr, sizeof(local_addr)) == SOCKET_ERROR) 
    {
        cout << "bind failed: " << WSAGetLastError() << endl;
        closesocket(s); WSACleanup(); return 1;
    }

    if (listen(s, SOMAXCONN) == SOCKET_ERROR) 
    {
        cout << "listen: " << WSAGetLastError() << endl;
        closesocket(s); WSACleanup(); return 1;
    }

    cout << "Server receive ready" << endl << endl;

    while (true) 
    {
        sockaddr_in client_addr;
        int client_addr_size = sizeof(client_addr);

        SOCKET client_socket = accept(s, (sockaddr*)&client_addr, &client_addr_size);

        if (client_socket == INVALID_SOCKET) 
        {
            cout << "accept: " << WSAGetLastError() << endl;
            break;
        }

        SOCKET* arg = new SOCKET(client_socket);
        HANDLE h = CreateThread(NULL, 0, ThreadFunc,
            arg, 0, NULL);
        if (h) 
        {
            CloseHandle(h);      
        }
        else 
        {
            closesocket(client_socket);
            delete arg;
        }
    }

    closesocket(s);
    WSACleanup();
    return 0;
}