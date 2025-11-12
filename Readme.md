# 🦸‍♂️ Hero Level Classifier

This is a simple **C# console program** that reads a hero’s name and experience points (XP), then determines the hero’s level based on their XP value.

---

## 💡 Description

The program asks the user to input:
1. The hero’s **name**
2. The hero’s **XP** (experience points)

After receiving the input, the program classifies the hero into a level according to the XP range and displays a message showing the hero’s name and level.

---

## 🧮 Level Classification

| XP Range            | Level        |
|---------------------|--------------|
| `< 1000`            | Ferro        |
| `1000 - 1999`       | Bronze       |
| `2000 - 4999`       | Prata        |
| `5000 - 6999`       | Ouro         |
| `7000 - 7999`       | Platina      |
| `8000 - 8999`       | Ascendente   |
| `9000 - 9999`       | Imortal      |
| `>= 10000`          | Radiante     |

---

## 🧑‍💻 Example

### **Input**
Write Your Name and Your XP
Arthur
7500

### **Output**

The Hero Arthur is at the level Platina