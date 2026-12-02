Created By: Thomas Garcia  
Institution: Arizona State University  
Academic Level: Graduate  
Program at Time of Completion: Software Engineering  
Course: CSE 539: Applied Cryptography  
Assignment: Project 4 - RSA Project  
Date: September 18, 2026  

---
# Project 4: RSA Project  
---

A C# project developed for CSE 539: Applied Cryptography at Arizona State University. This project 
implements the RSA public-key cryptographic algorithm to perform encryption and decryption using large 
prime numbers and modular arithmetic. The program calculates the RSA parameters, including the modulus 
and Euler's totient function, implements the Extended Euclidean Algorithm to determine the private exponent, 
and uses modular exponentiation to encrypt and decrypt messages. Arbitrary-precision integer arithmetic is 
implemented using C#'s BigInteger structure to support cryptographic calculations involving extremely large numbers.

---
### Key Concepts & Implementation  
- RSA Algorithm: Implementing the RSA asymmetric encryption algorithm using public and private key parameters.  
- Prime Number Manipulation: Calculating large prime numbers from provided values using powers of two and subtraction.  
- Euler's Totient Function: Computing φ(n) using the product of the two prime numbers minus one.  
- Extended Euclidean Algorithm: Implementing a modular multiplicative inverse calculation to determine the private exponent (d).  
- BigInteger Arithmetic: Utilizing C#'s BigInteger structure to perform calculations involving extremely large integers without
- overflow.  
- Modular Exponentiation: Applying modular arithmetic to efficiently perform RSA encryption and decryption.  
- RSA Encryption: Encrypting a plaintext message using the public exponent (e) and modulus (n).  
- RSA Decryption: Recovering the original plaintext using the private exponent (d) and modulus (n).  
- Command-Line Argument Processing: Accepting prime number parameters, ciphertext, and plaintext through command-line arguments.  

---
# Technologies  
- C#  
- .NET 8.0  
- System.Numerics (BigInteger)  
- RSA Public-Key Cryptography  
- Extended Euclidean Algorithm  
- Modular Arithmetic  
- Modular Exponentiation  

---
### Security Context  
This project demonstrates asymmetric cryptography through the implementation of the RSA encryption algorithm. RSA relies on 
the mathematical relationship between two large prime numbers to generate a public and private key pair. The public exponent 
and modulus are used for encryption, while the private exponent allows the original message to be recovered through 
decryption.  

The implementation highlights the importance of number theory, prime factorization, Euler's totient function, and modular 
multiplicative inverses in public-key cryptography.  

The Extended Euclidean Algorithm is particularly important because it provides a method for calculating the modular 
multiplicative inverse required to derive the private key. The resulting implementation demonstrates how mathematical 
principles are translated into practical cryptographic operations.  

*Example usage:*  
The program accepts six command-line arguments in the following order:  
1. p_e - First prime number exponent component  
2. p_c - First prime number subtraction component  
3. q_e - Second prime number exponent component  
4. q_c -- Second prime number subtraction component  
5. Ciphertext - Encrypted message in base 10  
6. Plaintext - Original message in base 10  

> dotnet run <p_e> <p_c> <q_e> <q_c> <ciphertext> <plaintext>  

Given input from assignment:  
For convenience, the example arguments are configured in the Visual Studio debug launch profile. The program also accepts salt directly through command-line arguments.
> dotnet run 254 1223 251 1339 66536047120374145538916787981868004206438539248910734713495276883724693574434582104900978079701174539167102706725422582788481727619546235440508214694579 1756026041

*Expected output format:*  
Decrypted Plaintext:  
<decrypted message>  

Encrypted Ciphertext:  
<encrypted message>  

The program verifies both operations by comparing the calculated decrypted plaintext and encrypted ciphertext against the
supplied values  

*Example image:*  
<img width="1119" height="629" alt="image" src="https://github.com/user-attachments/assets/28495250-d869-4087-be37-fbe8e1fbc11b" />
