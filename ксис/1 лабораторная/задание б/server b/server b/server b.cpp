#include <winsock2.h>
#include <ws2tcpip.h>
#include <iostream>
#include <string>
#pragma comment(lib, "ws2_32.lib")
using namespace std;

int main() {
    WORD wVersionRequested;
    WSADATA wsaData;
    wVersionRequested = MAKEWORD(2, 2);
    WSAStartup(wVersionRequested, &wsaData);

    SOCKET listener = socket(AF_INET, SOCK_STREAM, IPPROTO_TCP);

    sockaddr_in addr;
    memset(&addr, 0, sizeof(addr));
    addr.sin_family = AF_INET;
    addr.sin_port = htons(1280);
    addr.sin_addr.s_addr = INADDR_ANY;

    if (bind(listener, (sockaddr*)&addr, sizeof(addr)) == SOCKET_ERROR) {
        cout << "bind: " << WSAGetLastError() << endl;
        return 1;
    }

    if (listen(listener, 1) == SOCKET_ERROR) {
        cout << "listen: " << WSAGetLastError() << endl;
        return 1;
    }

    cout << "Server slushaet port 1280..." << endl;

    SOCKET client = accept(listener, nullptr, nullptr);
    if (client == INVALID_SOCKET) {
        cout << "accept: " << WSAGetLastError() << endl;
        return 1;
    }

    cout << "Klient podklyuchilsya" << endl;

    char buf[256];
    int totalReceived = 0;
    int n;

    while (totalReceived < 10000) {
        n = recv(client, buf, sizeof(buf), 0);
        if (n <= 0) break;

        totalReceived += n;
        cout << "recv() vernul: " << n
            << " bayt (vsego naboralos': " << totalReceived << ")" << endl;
    }

    cout << "Itogo poluchili: " << totalReceived << " bayt" << endl;

    string reply = to_string(totalReceived);
    send(client, reply.c_str(), (int)reply.size(), 0);

    closesocket(client);
    closesocket(listener);
    WSACleanup();
    return 0;
}