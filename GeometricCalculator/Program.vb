Imports System

Module Program
    
    ' Math functions 
    Function RectangleArea(width As Double, height As Double) As Double
        Return width * height
    End Function
    
    Function TriangleArea(base As Double, height As Double) As Double
        Return 0.5 * base * height
    End Function
    
    Function CircleArea(radius As Double) As Double
        Return Math.PI * (radius * radius)
    End Function
    
    ' func gets called from shape case selection
    Function SaveCalculation(currentShape As String,calculation As Double)
        Select Case currentShape
            Case "rectangle"
                RectangleCalculations(RectangleCalculations.Length) = calculation
            Case "triangle"
                TriangleCalculations(TriangleCalculations.Length) = calculation
            Case "circle"
                CircleCalculations(CircleCalculations.Length) = calculation
            End Select    
    End Function
    
    Function LoadCalculations()
        
    End Function
    
    ' array contains data
    Dim RectangleCalculations() As Double = Array.Empty(Of Double)
    Dim TriangleCalculations() As Double = Array.Empty(Of Double)
    Dim CircleCalculations() As Double = Array.Empty(Of Double)   
    
    Sub Main()
        ' variable for the whileloop
        Dim continueProgram As Boolean = True
        
        ' While loop
        Do While continueProgram
        ' outputs
        Console.WriteLine("GEOMETRIC AREA CALCULATOR V0.0.3")
        Console.WriteLine("--------------------------------")
        Console.WriteLine("Pick a shape: 1. Rectangle,  2. Triangle or 3. Circle")
        ' inputs
        Dim userChoice As String = Console.ReadLine().ToLower()
        
        ' case selection
        Select Case userChoice
         Case "rectangle", "1"
            Console.WriteLine("You've selected Rectangle" & vbCrLf & "Enter width:")
            Dim caseWidth As Double = Console.ReadLine()
            Console.WriteLine($"You've entered {caseWidth}" & vbCrLf & "Enter height: ")
            Dim caseHeight As Double = Console.ReadLine()
            Dim rectangleSum As Double = RectangleArea(caseWidth, caseHeight)
            Console.WriteLine($"You've entered {caseWidth} and {caseHeight}" & vbCrLf & $"The area of your rectangle is {rectangleSum}") ' subject to change
            Console.WriteLine("--------------------------------" & vbCrLf & "Would you like to save this calculation?")
            Dim userStore As String = Console.ReadLine().ToLower()
            If userStore = "y" Or userStore = "yes" Then SaveCalculation(userChoice, rectangleSum) 
             
             
         Case "triangle", "2"
             Console.WriteLine("You've selected Triangle" & vbCrLf & "Enter base:")
             Dim caseBase As Double = Console.ReadLine()
             Console.WriteLine($"You've enetered {caseBase}" & vbCrLf & "Enter height: ")
             Dim caseHeight As Double = Console.ReadLine()
             Dim triangleSum As Double = TriangleArea(caseBase, caseHeight)
             Console.WriteLine($"You've entered {caseBase} and {caseHeight}" & vbCrLf & $"The area of your triangle is {triangleSum}")
             Console.WriteLine("--------------------------------" & vbCrLf & "Would you like to save this calculation?")
             Dim userStore As String = Console.ReadLine().ToLower()
             If userStore = "y" Or userStore = "yes" Then SaveCalculation(userChoice, triangleSum) 
             
         Case "Circle", "3"
             Console.WriteLine("You've Selected Circle" & vbCrLf & "Enter radius:")
             Dim caseRadius As Double = Console.ReadLine()
             Dim circleSum As Double = Math.Round(CircleArea(caseRadius), 2)
             Console.WriteLine($"You've enetered {caseRadius}" & vbCrLf & $"The area of your circle is {circleSum}")
             Dim userStore As String = Console.ReadLine().ToLower()
             If userStore = "y" Or userStore = "yes" Then SaveCalculation(userChoice, circleSum) 
             
        Case Else
            Console.WriteLine("Invalid input, e.g '1' or 'Rectangle'")
        End Select
            
        ' case for menu #2    
        Console.WriteLine("Would you like to calculate again?")
        Dim userInput As String = Console.ReadLine().ToLower()    
            If userInput = "n" or userInput = "no" Then
                continueProgram = False
            End If
        Loop 
    End Sub
End Module
