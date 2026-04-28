#  Password Security Checker  

##  Descriere

Password Security Checker  este o aplicație console scrisă în C# care evaluează nivelul de securitate al unei parole introduse de utilizator.

Aplicația analizează parola pe baza mai multor criterii (lungime, complexitate, pattern-uri slabe) și oferă:

* un scor de securitate (0–100)
* clasificare (Weak / Medium / Strong)
* estimare a timpului necesar pentru spargere
* sugestii pentru îmbunătățirea parolei

---

## Funcționalități principale

###  Analiză complexitate

Verifică dacă parola conține:

* litere mari
* litere mici
* cifre
* caractere speciale
* lungime minimă (8 caractere)
* lungime recomandată (12+ caractere)

---

### Detectare vulnerabilități

Aplicația identifică:

* parole comune (ex: `123456`, `password`, `parola123`)
* pattern-uri slabe:

  * cuvinte comune (`admin`, `parola`, `user`)
  * ani (`2005`, `2020`)
  * secvențe (`1234`, `abcd`, `qwerty`)
  * caractere repetate (`aaaa`, `1111`)
  * format predictibil (`parola123`)

---

###  Scor de securitate

Parola primește un scor între **0 și 100**, în funcție de:

* complexitate
* lungime
* penalizări pentru vulnerabilități

Clasificare:

* **0–39** → Weak Password
* **40–74** → Medium Password
* **75–100** → Strong Password

---

###  Estimare timp de spargere

Aplicația estimează timpul necesar pentru spargerea parolei:

* bazat pe brute-force (dimensiunea setului de caractere)
* ajustat pentru parole slabe:

  * parole comune → *Instantly*
  * pattern-uri slabe → *Seconds or minutes*

---

###  Sugestii inteligente

În funcție de rezultat, aplicația oferă recomandări precum:

* creșterea lungimii
* adăugarea de caractere speciale
* evitarea pattern-urilor predictibile

---

##  Cum se rulează

1. Clonează repository-ul:

```bash
git clone https://github.com/SebastianB2502/PasswordStrengthChecker.git
```

2. Deschide proiectul în Visual Studio

3. Rulează aplicația:

```bash
Ctrl + F5
```

---

##  Tehnologii utilizate

* C#
* .NET (Console Application)
* LINQ

---

##  Exemple

### Parolă slabă:

```
parola2005
→ Weak Password
→ Estimated Crack Time: Seconds or minutes
```

### Parolă puternică:

```
l#-OO(B@5Wp3
→ Strong Password
→ Estimated Crack Time: milioane de ani
```

---

##  Posibile îmbunătățiri

* integrare cu baze de date de parole compromise (HaveIBeenPwned)
* interfață grafică (WPF / WinForms)
* analiză bazată pe entropie reală
* export rezultate

##

---

###  Parolă slabă

<img width="1110" height="586" alt="parolaslaba" src="https://github.com/user-attachments/assets/f029d52c-4e67-448b-987f-b47a2410b9a6" />

---

###  Parolă puternică

<img width="1115" height="592" alt="parolaputernica" src="https://github.com/user-attachments/assets/dc0ebf21-dcfe-4e53-867e-7ebfb81e43d6" />

---

##  Scopul proiectului

Acest proiect a fost realizat pentru a înțelege concepte de bază din securitatea parolelor, precum:
- complexitatea parolelor
- atacuri de tip brute-force vs dictionary
- detectarea pattern-urilor slabe.

---
##  Disclaimer

Acest tool oferă o estimare educațională și nu garantează securitatea reală a parolelor.
