Imports System

Module Program
    ' Math functions poop 
    Function RectangleArea(width As Double, height As Double) As Double
        Return width * height
    End Function
    
    Function TriangleArea(base As Double, height As Double) As Double
        Return 0.5 * base * height
    End Function
    
    Function CircleArea(radius As Double) As Double
        Return Math.PI * (radius * radius)
    End Function
    
    Function FactorialRecursion(userFact As Double) As Double
        If userFact <= 1 Then
            Return 1
        End If
        
        Return userFact * FactorialRecursion(userFact - 1)
    End Function
    
    ' array contains data, user's calculations
    Dim RectangleCalculations(99) As Double
    Dim TriangleCalculations(99) As Double 
    Dim CircleCalculations(99) As Double 
    
    ' index variables for our arrays above
    Dim rectIndex As Integer = 0
    Dim triIndex As Integer = 0
    Dim circIndex As Integer = 0
    
    ' this procedure is for saving 
    Sub saveCalculation(currentShape As String, calculation As Double)
        Select Case currentShape
            Case "rectangle"
                If rectIndex < RectangleCalculations.Length Then
                    RectangleCalculations(rectIndex) = calculation
                    rectIndex += 1
                Else    
                    Console.WriteLine("Rectangle save is full")
                End If
            Case "triangle"
                If triIndex < TriangleCalculations.Length Then
                    TriangleCalculations(triIndex) = calculation
                    triIndex += 1
                Else    
                    Console.WriteLine("Triangle save is full")
                End If
            Case "circle"
                If circIndex < CircleCalculations.Length Then
                    CircleCalculations(circIndex) = calculation
                    circIndex += 1
                Else
                    Console.WriteLine("Circle save is full")
                End If
        End Select
    End Sub
    
    'This procedure is for loading (also outputs in a table)
    Sub loadCalculation()
        Console.WriteLine("====================================")
        Console.WriteLine("  SAVED CALCULATIONS (TABLE FORMAT)")
        Console.WriteLine("====================================")
        Console.WriteLine("No | Shape      | Result")
        Console.WriteLine("------------------------------")
        
        ' counter variable for table output e.g No = 1
        Dim counter As Integer = 1

        ' Rectangle results
        For i As Integer = 0 To rectIndex - 1
            Console.WriteLine($"{counter,2} | Rectangle  | {RectangleCalculations(i)}")
            counter += 1
        Next

        ' Triangle results
        For i As Integer = 0 To triIndex - 1
            Console.WriteLine($"{counter,2} | Triangle   | {TriangleCalculations(i)}")
            counter += 1
        Next

        ' Circle results
        For i As Integer = 0 To circIndex - 1
            Console.WriteLine($"{counter,2} | Circle     | {CircleCalculations(i)}")
            counter += 1
        Next

        If counter = 1 Then
            Console.WriteLine("No saved calculations yet.")
        End If

        Console.WriteLine("====================================")
    End Sub
    
    Sub Main()
        ' variable for the whileloop
        Dim continueProgram As Boolean = True
        
        ' While loop
        Do While continueProgram
        ' outputs
        Console.WriteLine("====================================")    
        Console.WriteLine("GEOMETRIC AREA CALCULATOR V0.0.6")
        Console.WriteLine("====================================")
        Console.WriteLine("Select an Option:" & 
                          vbCrLf & "1. Rectangle" & 
                          vbCrLf & "2. Triangle" & 
                          vbCrLf & "3. Circle" & 
                          vbCrLf & "4. Load Saved Calculations" &
                          vbCrLf & "5. Factorial Recursive" &
                          vbCrLf & "====================================")
        ' inputs
        Dim userChoice As String = Console.ReadLine().ToLower()
        
        ' rectangle case
        Select Case userChoice
         Case "rectangle", "1"
            Console.WriteLine("You've selected Rectangle" &
                              vbCrLf & "Enter width:")
             
            Dim caseWidth As Double = Console.ReadLine()
            Console.WriteLine($"You've entered {caseWidth}" & 
                              vbCrLf & "Enter height: ")
             
            Dim caseHeight As Double = Console.ReadLine()
            Dim rectangleSum As Double = Math.Round(RectangleArea(caseWidth, caseHeight), 2)
            Console.WriteLine($"You've entered {caseWidth} and {caseHeight}" & 
                              vbCrLf & $"The area of your rectangle is {rectangleSum}")
             
            Console.WriteLine("====================================" & 
                              vbCrLf & "Would you like to save this calculation?")
            Dim userStore As String = Console.ReadLine().ToLower()
            If userStore = "y" OrElse userStore = "yes" Then saveCalculation("rectangle", rectangleSum) 
             
         ' triangle case    
         Case "triangle", "2"
             Console.WriteLine("You've selected Triangle" & 
                               vbCrLf & "Enter base:")
             
             Dim caseBase As Double = Console.ReadLine()
             Console.WriteLine($"You've entered {caseBase}" & 
                               vbCrLf & "Enter height: ")
             
             Dim caseHeight As Double = Console.ReadLine()
             Dim triangleSum As Double = Math.Round(TriangleArea(caseBase, caseHeight), 2)
             Console.WriteLine($"You've entered {caseBase} and {caseHeight}" & 
                               vbCrLf & $"The area of your triangle is {triangleSum}")
             
             Console.WriteLine("====================================" & 
                               vbCrLf & "Would you like to save this calculation?")
             Dim userStore As String = Console.ReadLine().ToLower()
             If userStore = "y" OrElse userStore = "yes" Then saveCalculation("triangle", triangleSum) 
          
         ' circle case    
         Case "circle", "3"
             Console.WriteLine("You've Selected Circle" & 
                               vbCrLf & "Enter radius:")
             
             Dim caseRadius As Double = Console.ReadLine()
             Dim circleSum As Double = Math.Round(CircleArea(caseRadius), 2)
             Console.WriteLine($"You've enetered {caseRadius}" & 
                               vbCrLf & $"The area of your circle is {circleSum}")
             
             Console.WriteLine("====================================" & 
                               vbCrLf & "Would you like to save this calculation?")
             Dim userStore As String = Console.ReadLine().ToLower()
             If userStore = "y" OrElse userStore = "yes" Then saveCalculation("circle", circleSum) 
             
         'This calls procedure loadCalculation    
         Case "load", "4"
             Console.WriteLine("Loading...")
             loadCalculation()
         
         Case "factorial", "5", "fact"
             Console.WriteLine("You've selected 'Factorial'" & 
                               vbCrLf & "Which number would you like the factorial for?:")
             Dim userInput2 As String = Console.ReadLine()
             Dim userFact As Double
             
             If Double.TryParse(userInput2, userFact) Then
                 Console.WriteLine("====================================" & 
                                   vbCrLf & $"The factorial of {userFact} is: " & FactorialRecursion(userFact)) 
                 Else
                     Console.WriteLine("Invalid input. Please enter a valid number.")
             End If
             
        Case Else
            Console.WriteLine("Invalid input, e.g '1' or 'Rectangle'")
        End Select
            
        ' case for menu #2    
        Console.WriteLine("Would you like to go back to the main menu?")
        Dim userInput As String = Console.ReadLine().ToLower()    
            If userInput = "n" or userInput = "no" Then
                continueProgram = False
            End If
        Loop 
    End Sub
End Module
