.586P
.MODEL FLAT, STDCALL
includelib kernel32.lib
includelib user32.lib

ExitProcess PROTO : DWORD
MessageBoxA PROTO : DWORD, : DWORD, : DWORD, : DWORD

.STACK 4096

.CONST
MB_OK EQU 0

.DATA
a DWORD 3
b DWORD 4
sum DWORD ?

MSG BYTE "Результат сложения = "
DIGIT BYTE ?
	  BYTE 0
CAPT BYTE "asm02", 0

.CODE
main PROC
	mov eax, a
	add eax, b
	mov sum, eax

	add al, '0'
	mov DIGIT, al

	INVOKE MessageBoxA, 0, OFFSET MSG, OFFSET CAPT, MB_OK

	push 0
	call ExitProcess
main ENDP
end main