contra = "1234"
intentos = 0
max_intentos = 3

while intentos < max_intentos:
    entrada = input("Ingrese la contraseña: ")
    if entrada == contra:
        print("Acceso correcto")
        break
    else:
        intentos += 1
        print("Contraseña incorrecta")
else:
    print("Has excedido los 3 intentos. Acceso denegado")