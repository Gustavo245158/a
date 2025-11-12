consumo = float(input("Ingese el consumo de KWh: "))

if consumo <= 100:
    tarifa = consumo * 0.50 
    print("La tarifa de pago de kWh es: ",tarifa)
elif consumo > 100:
    tarifa = consumo * 0.70 
    print("La tarifa de pago de kWh es: ",tarifa)


