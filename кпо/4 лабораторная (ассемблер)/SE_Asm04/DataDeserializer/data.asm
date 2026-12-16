.586
.model flat, stdcall
.stack 4096

includelib kernel32.lib
ExitProcess PROTO, dwExitCode:DWORD

.data
long1_type  BYTE   01h
long1_val   SDWORD 4
long2_type  BYTE   01h
long2_val   SDWORD 6475
long3_type  BYTE   01h
long3_val   SDWORD 236564728
long4_type  BYTE   01h
long4_val   SDWORD -3428908
ubyte1_type BYTE   02h
ubyte1_val  BYTE   3
ubyte2_type BYTE   02h
ubyte2_val  BYTE   43
ubyte3_type BYTE   02h
ubyte3_val  BYTE   215

.code
main PROC
    mov eax, long1_val
    mov eax, long2_val
    mov eax, long3_val
    mov eax, long4_val
    movzx ebx, ubyte1_val
    movzx ebx, ubyte2_val
    movzx ebx, ubyte3_val
	invoke ExitProcess, 0
main ENDP
END main
