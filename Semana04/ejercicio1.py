promedio = 4

def saludar():
    print("Hola como estas")

def saludar2():
    print("Bienvenido al cuerso")

def operacion1():
    a = 4
    b = 5
    return a+b

def suma(n1,n2):
    return n1 + n2

def presentar(nombre= "Invitado"):
    print("Con uds: ",nombre)

def calcular():
    global promedio
    numero = 5
    promedio = numero + promedio
    print(promedio)

saludar()
saludar2()
saludar()
r = operacion1()
print("Respuesta: ",r)
print("Suma01: ", suma(8,4))
presentar("Juan")
presentar()

calcular()
