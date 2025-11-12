n = int(input("Ingrese numero de terminos: "))

a = 0
b = 1
for i in range(1, n + 1):
    print(a)
    siguiente = a + b
    print(" ",siguiente)
    a = b
    print(" ",a)
    b = siguiente
    print(" ",b)