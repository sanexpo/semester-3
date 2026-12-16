.586
.model flat, stdcall

.code

getmin PROC USES esi, pArray:DWORD, elemCount:DWORD
    mov esi, pArray
    mov ecx, elemCount
    mov eax, [esi]

    dec ecx
    jz min_done

min_next:
    add esi, 4
    cmp DWORD PTR [esi], eax
    jge min_skip
    mov eax, [esi]

min_skip:
    loop min_next

min_done:
    ret
getmin ENDP

getmax PROC USES esi, pArray:DWORD, elemCount:DWORD
    mov esi, pArray
    mov ecx, elemCount
    mov eax, [esi]

    dec ecx
    jz max_done

max_next:
    add esi, 4
    cmp DWORD PTR [esi], eax
    jle max_skip
    mov eax, [esi]

max_skip:
    loop max_next

max_done:
    ret
getmax ENDP

END