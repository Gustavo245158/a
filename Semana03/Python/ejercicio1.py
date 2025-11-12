print("Seleccione un cargo")
print("1. Gerente")
print("2. Asistente")
print("3. Administrador")
print("4. Supervisor")
print("5. Operario")

opcion = int(input("Seleccione una opción: "))

match opcion:
    case 1:
        print("Su sueldo es 7500")
    case 2:
        print("Su sueldo es 6000")
    case 3:
        print("Su sueldo es 4200")
    case 4:
        print("Su sueldo es 3000")
    case 5:
        print("Su sueldo es 2500")
    