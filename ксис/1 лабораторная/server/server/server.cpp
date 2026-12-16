#include <winsock2.h>
#include <iostream>
#include <stdlib.h>
#include <string.h>
#include <windows.h>
using namespace std;
#pragma comment(lib, "ws2_32.lib")

int main() 
{

    WORD wVersionRequested;
    WSADATA wsaData;
    wVersionRequested = MAKEWORD(2, 2);
    WSAStartup(wVersionRequested, &wsaData);

    const char* names[] = { "nol","odin","dva","tri","chetyre",
                      "pyat","shest","sem","vosem","devyat","desyat" };

    struct sockaddr_in local;
    local.sin_family = AF_INET;
    local.sin_port = htons(1280);
    local.sin_addr.s_addr = htonl(INADDR_ANY);

    SOCKET s = socket(AF_INET, SOCK_STREAM, 0);

    bind(s, (struct sockaddr*)&local, sizeof(local));
    listen(s, SOMAXCONN);

    cout << "Server started, waiting for connections..." << endl;

    while (true) {
        struct sockaddr_in remote;
        int size = sizeof(remote);

        SOCKET s2 = accept(s, (struct sockaddr*)&remote, &size);

        char buf[255];
        int n = recv(s2, buf, sizeof(buf) - 1, 0);

        if (n > 0) {
            buf[n] = '\0';   

            int number = atoi(buf);
            const char* answer;
            const char err[] = "error: number must be 0..10";

            if (number >= 0 && number <= 10)
                answer = names[number];
            else
                answer = err;
            Sleep(5000);
            send(s2, answer, (int)strlen(answer), 0);
        }

        closesocket(s2);
    }

    closesocket(s);
    WSACleanup();
    return 0;
}
