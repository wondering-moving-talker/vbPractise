Option Strict On 

 

Module Module1 

    Dim cAnswer As Integer = 0 

    Sub Main() 

        'initialise variables and random numbers 

        Dim answer As Integer 

        Dim counter As Integer = 0 

        Dim correct As Integer = 0 

        Dim qNo As Integer = 0 

        Dim myRandom As New Random 

        Dim playAgain As Boolean = True 

        Dim totalScore As Integer = 0 
        dim totalIncorrect as integer = 0
        dim difficulty as integer

 

        Dim userinput As String = "" 

        Do 

            'initialise correct here so that they don't have to play infinitely 

            correct = 0 

            qNo = 0 

            Do 

                'call a sub to generate numbers, output the calculation, and define the answer 

                'modify to do difficulty 
                If totalIncorrect > 20 Then
                    totalIncorrect = 20
                End If

                If totalScore > 30 Then
                    totalScore = 30
                End if
                'makes it so that one value cannot become incredibly heavily weighted yet the hardest level is possible
                difficulty = totalScore \ 5 - (totalIncorrect \ 10)
                
                if difficulty > 2 Then
                    difficulty = 2
                end if

               select case difficulty
                    case -2
                        qAndALevelMinus2()
                    case -1
                        qAndALevelMinus1()
                    case 0
                        qAndALevel0()
                    case 1
                        qAndALevel1()
                    case 2
                        qAndALevel2()
                end select
 

 

                'if the answer is correct, congratualte 

                userinput = Console.ReadLine() 

 

 

                If IsNumeric(userinput) Then 

 

                    answer = Convert.ToInt32(userinput) 

 

                    If answer = cAnswer Then 

                        correct = correct + 1 

                        totalScore = totalScore + 1 

                        Console.WriteLine("Congratulations, you were correct.") 

                        'if inncorrect, commisserate 

                    Else 

                        Console.WriteLine("Comisserations, you were incorrect, the correct answer was " + Convert.ToString(cAnswer)) 
                        totalIncorrect = totalIncorrect + 1

                    End If 

 

                Else 

                    Console.WriteLine("Sorry, you have to enter a number") 

                End If 

                'repeat until the number of correct answers is 10 

                qNo = qNo + 1 

                'increments the quesction number by 1 once the question has been answered 

 

            Loop Until correct = 3
         

            Console.WriteLine("You took " + Convert.ToString(qNo) + " questions to answer 10 correctly.") 

 

            'ask the user if they would like to play again 

            Console.WriteLine("Would you like to play again? (Y/N)") 

            ''store the answer and validate 

            Dim looping As Boolean = True 

 

            Do 

                userinput = Console.ReadLine().ToUpper 

                If userinput = "Y" Then 

                    looping = False 

                ElseIf userinput = "N" Then 

                    looping = False 

                Else 

                    Console.WriteLine("Please answer Y/N.") 

                End If 

            Loop Until looping = False 

            'read answer and respond accordingly 

 

            If userinput = "Y" Then 

                playAgain = True 

            Else 

                playAgain = False 

            End If 

 

        Loop Until playAgain = False 

    End Sub 

 

    Sub qAndALevel0() 

        Dim myRandom As New Random 

        Dim operation As Integer 

        Dim number1, number2 As Integer 

 

        'generate another random number to decide the operation 

        operation = myRandom.Next(1, 5) 

 

        Select Case operation 

            Case 1 

                number1 = myRandom.Next(50, 151) 

                number2 = myRandom.Next(50, 151) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " + " + Convert.ToString(number2) + "?") 

                cAnswer = number1 + number2 

            Case 2 

                number1 = myRandom.Next(50, 151) 

                number2 = myRandom.Next(50, 151) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " - " + Convert.ToString(number2) + "?") 

                cAnswer = number1 - number2 

            Case 3 

                number1 = myRandom.Next(5, 13) 

                number2 = myRandom.Next(5, 13) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " * " + Convert.ToString(number2) + "?") 

                cAnswer = number1 * number2 

            Case 4 

                number1 = myRandom.Next(5, 13) 

                number2 = myRandom.Next(5, 13) 

                cAnswer = number1 * number2 

                Console.WriteLine("What is " + Convert.ToString(cAnswer) + " / " + Convert.ToString(number2) + "?") 

                cAnswer = number1 

        End Select 

    End Sub 

 

    Sub qAndALevel1() 

        Dim myRandom As New Random 

        Dim operation As Integer 

        Dim number1, number2 As Integer 

 

        'generate another random number to decide the operation 

        operation = myRandom.Next(1, 5) 

 

        Select Case operation 

            Case 1 

                number1 = myRandom.Next(50, 201) 

                number2 = myRandom.Next(50, 151) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " + " + Convert.ToString(number2) + "?") 

                cAnswer = number1 + number2 

            Case 2 

                number1 = myRandom.Next(50, 201) 

                number2 = myRandom.Next(50, 151) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " - " + Convert.ToString(number2) + "?") 

                cAnswer = number1 - number2 

            Case 3 

                number1 = myRandom.Next(5, 21) 

                number2 = myRandom.Next(5, 13) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " * " + Convert.ToString(number2) + "?") 

                cAnswer = number1 * number2 

            Case 4 

                number1 = myRandom.Next(5, 21) 

                number2 = myRandom.Next(5, 13) 

                cAnswer = number1 * number2 

                Console.WriteLine("What is " + Convert.ToString(cAnswer) + " / " + Convert.ToString(number2) + "?") 

                cAnswer = number1 

        End Select 

    End Sub 

Sub qAndALevel2() 

        Dim myRandom As New Random 

        Dim operation As Integer 

        Dim number1, number2 As Integer 

 

        'generate another random number to decide the operation 

        operation = myRandom.Next(1, 5) 

 

        Select Case operation 

            Case 1 

                number1 = myRandom.Next(50, 501) 

                number2 = myRandom.Next(50, 501) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " + " + Convert.ToString(number2) + "?") 

                cAnswer = number1 + number2 

            Case 2 

                number1 = myRandom.Next(50, 501) 

                number2 = myRandom.Next(50, 501) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " - " + Convert.ToString(number2) + "?") 

                cAnswer = number1 - number2 

            Case 3 

                number1 = myRandom.Next(5, 21) 

                number2 = myRandom.Next(5, 21) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " * " + Convert.ToString(number2) + "?") 

                cAnswer = number1 * number2 

            Case 4 

                number1 = myRandom.Next(5, 21) 

                number2 = myRandom.Next(5, 21) 

                cAnswer = number1 * number2 

                Console.WriteLine("What is " + Convert.ToString(cAnswer) + " / " + Convert.ToString(number2) + "?") 

                cAnswer = number1 

        End Select 

    End Sub

    Sub qAndALevelMinus1() 

        Dim myRandom As New Random 

        Dim operation As Integer 

        Dim number1, number2 As Integer 

 

        'generate another random number to decide the operation 

        operation = myRandom.Next(1, 5) 

 

        Select Case operation 

            Case 1 

                number1 = myRandom.Next(25, 101) 

                number2 = myRandom.Next(25, 101) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " + " + Convert.ToString(number2) + "?") 

                cAnswer = number1 + number2 

            Case 2 

                number1 = myRandom.Next(25, 101) 

                number2 = myRandom.Next(25, 101) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " - " + Convert.ToString(number2) + "?") 

                cAnswer = number1 - number2 

            Case 3 

                number1 = myRandom.Next(4, 11) 

                number2 = myRandom.Next(4, 11) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " * " + Convert.ToString(number2) + "?") 

                cAnswer = number1 * number2 

            Case 4 

                number1 = myRandom.Next(4, 11) 

                number2 = myRandom.Next(4, 11) 

                cAnswer = number1 * number2 

                Console.WriteLine("What is " + Convert.ToString(cAnswer) + " / " + Convert.ToString(number2) + "?") 

                cAnswer = number1 

        End Select 
    end sub

        Sub qAndALevelMinus2() 

        Dim myRandom As New Random 

        Dim operation As Integer 

        Dim number1, number2 As Integer 

 

        'generate another random number to decide the operation 

        operation = myRandom.Next(1, 5) 

 

        Select Case operation 

            Case 1 

                number1 = myRandom.Next(10, 51) 

                number2 = myRandom.Next(10, 51) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " + " + Convert.ToString(number2) + "?") 

                cAnswer = number1 + number2 

            Case 2 

                number1 = myRandom.Next(10, 51) 

                number2 = myRandom.Next(10, 51) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " - " + Convert.ToString(number2) + "?") 

                cAnswer = number1 - number2 

            Case 3 

                number1 = myRandom.Next(2, 11) 

                number2 = myRandom.Next(2, 11) 

                Console.WriteLine("What is " + Convert.ToString(number1) + " * " + Convert.ToString(number2) + "?") 

                cAnswer = number1 * number2 

            Case 4 

                number1 = myRandom.Next(2, 11) 

                number2 = myRandom.Next(2, 11) 

                cAnswer = number1 * number2 

                Console.WriteLine("What is " + Convert.ToString(cAnswer) + " / " + Convert.ToString(number2) + "?") 

                cAnswer = number1 

        End Select 

    End Sub
End Module 