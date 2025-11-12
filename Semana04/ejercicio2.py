def mayorTres(a,b,c):
    mayor = a
    if(b>mayor):
        mayor = b 
    if(c>mayor):
        mayor = c 
    return mayor

n1 = int(input("Ingrese el primer número: "))
n2 = int(input("Ingrese el segundo número: "))
n3 = int(input("Ingrese el tercer número: "))


r = mayorTres(n1,n2,n3)
print("El mayor es: ",r)