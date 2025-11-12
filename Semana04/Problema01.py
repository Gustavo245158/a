def convert_acent(metros):
    centimetro = metros*100
    pulgadas = metros*39.37
    pies = metros* 3.281
    return centimetro, pulgadas, pies

metros = float(input("Ingrese cantidad de metros: "))

cent, pulg, pies = convert_acent(metros)

print(f"\nEquivalencias de {metros} metros:")
print(f"Centímetros: {cent:.2f}")
print(f"Pulgadas: {pulg:.2f}")
print(f"Pies: {pies:.2f}")



