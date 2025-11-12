def contarVocales(palabra):
    palabra = palabra.lower()
    contador = 0
    for letra in palabra:
        if letra in "aeiou":
            contador += 1
    return contador

palabra = input("Ingrese una palabra: ")
cantidad = contarVocales(palabra)
print("La palabra contiene ",cantidad," Vocales") 