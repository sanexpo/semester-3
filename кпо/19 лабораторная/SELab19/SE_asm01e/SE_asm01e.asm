.586
.model flat, stdcall

includelib kernel32.lib

GetStdHandle       PROTO :DWORD
SetConsoleOutputCP PROTO :DWORD
WriteConsoleA      PROTO :DWORD, :DWORD, :DWORD, :DWORD, :DWORD

getmin      PROTO :DWORD, :DWORD
getmax      PROTO :DWORD, :DWORD
printconsole PROTO :DWORD
int_to_char  PROTO :SDWORD

STD_OUTPUT_HANDLE EQU -11

.const
    prefix  BYTE "getmax + getmin = ", 0
    newLine BYTE 13, 10, 0

.data
    values      SDWORD 7, -12, 4, 9, 0, 3, -2, 5, 8, 1
    minValue    SDWORD ?
    numberText  BYTE 12 DUP(0)
    charsWritten DWORD ?

.code
main PROC C 
    invoke SetConsoleOutputCP, 1251
    invoke printconsole, OFFSET prefix

    push LENGTHOF values
    push OFFSET values
    call getmin
    mov minValue, eax

    push LENGTHOF values
    push OFFSET values
    call getmax
    add eax, minValue

    invoke int_to_char, eax
    invoke printconsole, eax
    invoke printconsole, OFFSET newLine

    xor eax, eax
    ret
main ENDP

printconsole PROC USES esi, pText:DWORD
    invoke GetStdHandle, STD_OUTPUT_HANDLE

    mov esi, pText
    mov ecx, 0

count_chars:
    cmp BYTE PTR [esi + ecx], 0
    je write_text
    inc ecx
    jmp count_chars

write_text:
    invoke WriteConsoleA, eax, esi, ecx, OFFSET charsWritten, 0
    ret
printconsole ENDP

int_to_char PROC USES ebx edi, value32:SDWORD
    mov edi, OFFSET numberText
    add edi, SIZEOF numberText - 1
    mov BYTE PTR [edi], 0

    mov eax, value32
    cmp eax, 0
    jge prepare_digits
    neg eax

prepare_digits:
    mov ebx, 10

write_digit:
    mov edx, 0
    div ebx
    add dl, '0'
    dec edi
    mov [edi], dl
    cmp eax, 0
    jne write_digit

    cmp value32, 0
    jge conversion_done
    dec edi
    mov BYTE PTR [edi], '-'

conversion_done:
    mov eax, edi
    ret
int_to_char ENDP

END
