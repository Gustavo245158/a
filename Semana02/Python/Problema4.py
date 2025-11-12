horas = float(input("Ingese las horas de estacionamiento: "))

if (horas ==1 or horas == 2):
    costo = horas * 5
    print("El costo de estacionamiento es: ",costo)
elif horas >=3:
    costo = 10 + ((horas-2)*3)
    print("El costo de estacionamiento es: ",costo)
