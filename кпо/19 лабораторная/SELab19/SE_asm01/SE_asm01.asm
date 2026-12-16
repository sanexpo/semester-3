.586
.model flat, stdcall
option casemap:none

includelib kernel32.lib

ExitProcess PROTO :DWORD
getmin PROTO :DWORD, :DWORD

.data
    values SDWORD 7, -12, 4, 9, 0, 3, -2, 5, 8, 1
    minResult SDWORD ?

.code
main PROC
    push LENGTHOF values
    push OFFSET values
    call getmin

    mov minResult, eax
    invoke ExitProcess, 0
main ENDP

getmin PROC USES esi, pArray:DWORD, elemCount:DWORD
    mov esi, pArray
    mov ecx, elemCount
    mov eax, [esi]

    dec ecx
    jz min_done

min_next:
    add esi, TYPE values
    cmp DWORD PTR [esi], eax
    jge min_skip
    mov eax, [esi]

min_skip:
    loop min_next

min_done:
    ret
getmin ENDP

END
