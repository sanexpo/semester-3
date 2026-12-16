.586
.MODEL FLAT, STDCALL
includelib kernel32.lib
includelib user32.lib

ExitProcess PROTO : DWORD

.STACK 4096

.CONST

.DATA
myBytes    byte  10h, 20h, 30h, 40h
myWords    word  8Ah, 3Bh, 44h, 5Fh, 99h  
myDoubles  dword 1, 2, 3, 4, 5, 6 
myPointer  dword myDoubles

arr        DWORD 5, 3, 0, 8, 2, 7, 1  

.CODE
main PROC
START:
	mov  esi, offset myWords
	mov  ax, [esi + 4]
	mov  bx, [esi + 2]

	mov  esi, offset arr
    mov  ecx, lengthof arr              
    mov  eax, 0                     
    mov  ebx, 1 

CYCLE:
    add  eax, [esi]                     

    push ecx                           
    mov  ecx, [esi]                     
    inc  ecx                            
    loop SKIP                           
    mov  ebx, 0                         
SKIP:
    pop  ecx                            

    add  esi, TYPE arr
    loop CYCLE

    push 0
    call ExitProcess
main ENDP

end main
