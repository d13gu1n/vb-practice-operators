Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Declaración de variables
        Dim valor1 As Double = 3 'Declaramos e incicializamos en la misma línea
        Dim valor2 As Double = 10
        Dim resultado As Double

        'Operamos con las variables
        'resultado = valor1 + valor2 'Operador Suma
        'resultado = valor1 - valor2 'Operador Resta
        'resultado = valor1 / valor2 'Operador División
        'resultado = valor1 * valor2 'Operador de Multiplicación
        'resultado = valor1 ^ valor2 'Operador Exponente
        'resultado = valor1 \ valor2 'Operador Entero
        'resultado = valor1 Mod valor2 'Operador Resto
        resultado = valor1 'resultado = 3
        'resultado += 1
        resultado *= valor2 'resultado = 3 * 10 = 30

        'Mostramos Resultado
        MsgBox(resultado)

    End Sub
End Class
