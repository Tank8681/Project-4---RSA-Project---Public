// Thomas Garcia
// Arizona State University
// Applied Cryptography
// Assignment #4 - RSA Project
// Resources Used:
// https://en.wikipedia.org/wiki/Extended_Euclidean_algorithm
// https://sites.millersville.edu/bikenaga/number-theory/extended-euclidean-algorithm/extended-euclidean-algorithm.html
// https://www.khanacademy.org/computing/computer-science/cryptography/modarithmetic/a/the-euclidean-algorithm
// https://www.math.cmu.edu/~bkell/21110-2010s/extended-euclidean.html
// https://www.youtube.com/watch?v=fz1vxq5ts5I
// https://www.youtube.com/watch?v=69ms55pT3wQ

// Assignment Started: 9/17/26
// Assignment Completed: 9/18/26
// Some code copied from my Diffiehellman assignment

// Imports
using System;
using System.Numerics;

// Main Class
class RSA
{
    // Create a static class called valueInverse that performs the Extended Euclidean Algorithm
    // Pass it the big integers aBase and modulus
    public static BigInteger valueInverse(BigInteger aBase, BigInteger modulus)
    {
        // Create two big integers, the original modulus and a zero altered one for future assigning
        // This will be used to adjust for a negative result
        BigInteger modulusZero = modulus;
        // Initalize coefficients for extended euclidean algorithm, x at 1 and y at 0
        BigInteger y = 0, x = 1;

        // Compare if the modulus evaluates to 1 then return 0
        // If modulus is 1 return 0 since anything modulus 1 is equal to 0
        if (modulus == 1) return 0;

        // Create a while loop to loop through aBase being larger than 1
        // This iterates through all multiples
        // Continue applying the algorithm as aBase is greater than 1
        // Keep reducing the values using divison and remainders
        while (aBase > 1)
        {
            // Create a new Big Integer quotient that is the quotient of the current aBase divided by the
            // Modulus
            // Also updates the coefficient that becomes the modular inverse
            BigInteger quotient = aBase / modulus;

            // Create a new biginteger j and assign it to the current modulus value. Temporarily saving
            // The original modulus value
            BigInteger j = modulus;

            // Set the passed modulus value in the class to aBase modulus itself
            // Modulus replaced by remainder
            modulus = aBase % modulus;

            // Set aBase equal to the j value, aka the previous modulus
            aBase = j;

            // Save y and j value before updating y
            j = y;

            // Now that j is 0, we can iterate y to be the sum of the subtraction of
            // x minus the quotient multiplied by itself
            // Update y using extended euclidean reoccurence, subtract current y
            // multiplied by the quotient from x
            y = x - quotient * y;

            // Now that y is updated, we can set x to the new j value
            // X is now updated as the old y value which was saved as j
            x = j;

        }

        // Ensure that if x is below 0 then we add modulusZero to itself
        // If inverse is negative add original modulus to x make positive
        if (x < 0) x += modulusZero;

        // Return the value of x which is the modular inverse created
        // by the extended euclidean algorithm
        return x;

    }

    // Create a new class main
    public static void Main(string[] args)
    {

        // Take in all inputs
        // Each int is a base 10
        int p_eInput = int.Parse(args[0]);
        int p_cInput = int.Parse(args[1]);
        int q_eInput = int.Parse(args[2]);
        int q_cInput = int.Parse(args[3]);
        // The big integer is the ciphertext which, when I printed it, was huge
        BigInteger ciphertextInput = BigInteger.Parse(args[4]);
        // Int again base 10
        int plaintextInput = int.Parse(args[5]);


        // Need to calculate q using q_e and q_c
        // Need to calculate p using p_e and p_c
        // p = (2^(p_e)) - (p_c)
        // q = (2^(q_e)) - (p_c)
        // Using big integer since its huge
        BigInteger pTotal = BigInteger.Pow(2, (int)p_eInput) - p_cInput;
        BigInteger qTotal = BigInteger.Pow(2, (int)q_eInput) - q_cInput;

        // Create a new biginteger to find N, which involves pqProduct
        BigInteger pqProduct = (pTotal * qTotal);

        // set biginteger pTotalSubtraction to pTotal minus 1
        BigInteger pTotalSubtraction = (pTotal - 1);

        // Set biginteger qTotalSubtraction to qTotal minus 1
        BigInteger qTotalSubtraction = (qTotal - 1);

        // Set biginteger phi to the product of qTotalSubtraction and pTotalSubtraction
        BigInteger phi = (qTotalSubtraction * pTotalSubtraction);

        // Set the e value to the assignments listed value
        int e = 65537;

        // Create a new integer d and run the valueInverse with parameters e and phi
        BigInteger d = valueInverse(e, phi);

        // Encryption, use the equation, Ciphertext = (Plaintext)^e (mod N)
        // Decryption, use the equation, Plaintext = (Ciphertext)^d (mod N)
        BigInteger ciphertextOutput = BigInteger.ModPow(plaintextInput, e, pqProduct);
        BigInteger plaintextOutput = BigInteger.ModPow(ciphertextInput, d, pqProduct);

        // Print the output information, compare it against the assignment
        // Create a new string with plaintextOutput and ciphertextOutput adding a comma between them
        // This is to ensure proper formatting
        string myOutput = (plaintextOutput + "," + ciphertextOutput);

        string expectedOutput = ("1756026041,66536047120374145538916787981868004206438539248910734713495276883724693574434582104900978079701174539167102706725422582788481727619546235440508214694579");
        string actualOutput = (myOutput);


        // Print the myOutput
        Console.WriteLine("Decrypted Plaintext: \n" + plaintextOutput);
        Console.WriteLine("Encrypted Ciphertext: \n" + ciphertextOutput);
        Console.WriteLine("Validation: " +
            (myOutput == expectedOutput ? "Succes" : "Failed"));

    }
}


// Extra Unused code
// Encryption
// int ciphertextOutput = (plaintextInput ^ e) % pqProduct;
// int plaintextOutput = (ciphertextInput ^ d) % pqProduct;
// int gcdCalculated = (int)BigInteger.GreatestCommonDivisor(e, phi);
// BigInteger d = (gcdCalculated % phi + phi) % phi;
// Console.WriteLine("This is the value d: " + d);
// Need to calculate bezout coefficients
// int a = 10;
// int b = 20;
// int d = (a*(1)) + (b*(-1));
// Console.WriteLine("The value for d is: " + d);
// Goal is to calculate the value of d
// Calculate value of d somehow using extended euclidean algorithm
// Step 1, multiply p and q
// int qTotal = ()
// Console.WriteLine("This is what p_eInput parsed is: " + p_eInput);
// Console.WriteLine("This is what p_cInput parsed is: " + p_cInput);
// Console.WriteLine("This is what the ciphertextInput is: " + ciphertextInput);
// Console.WriteLine("This is what the plaintextInput is : " + plaintextInput);
// Console.WriteLine("This is what pTotal is: " + pTotal);
// Console.WriteLine("This is what qTotal is: " + qTotal);
// Create a bool for testing, to see if the encryption and decryption work
// bool encryptionTest = (ciphertextInput == ciphertextOutput);
// bool decryptionTest = (plaintextInput == plaintextOutput);
// Value check writeline
// Console.WriteLine("Does d work and produce a value of 1? " + correctValueCheck);
// Verify d is correct by checking if the equation given evalutes to true
// plugging in d to e*d mod phi(n) should equal 1
// This is now moved to the bottom since its no longer necessary
// This was for debugging
// bool correctValueCheck = (((e*d) % phi) == 1);
// Console.WriteLine("The value of d is: " + d);
// string expectedOutput = "1756026041,66536047120374145538916787981868004206438539248910734713495276883724693574434582104900978079701174539167102706725422582788481727619546235440508214694579";
// bool isItTrue = (expectedOutput == myOutput);
// Console.WriteLine("It is: " + isItTrue);
