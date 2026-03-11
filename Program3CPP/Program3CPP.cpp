#include <iostream>
#include <string>

using namespace std;

class TheStrings {
private:
    string data;
public:
    TheStrings()
    {
        data = "";
        cout << "I called a default constructor" << endl;
    }
    TheStrings(string sth)
    {
        data = sth;
        cout << "I called a parameterized constructor" << endl;
    }
    TheStrings(const TheStrings& other)
    {
        data = other.data;
        cout << "I called a copy constructor" << endl;
    }

    int GetLength()
    {
        return data.length();
    }
    string getData()
    {
        return data;
    }
    TheStrings operator+(const TheStrings& other)
    {
        return TheStrings(this->data + other.data);
    }
    TheStrings operator*(int multiplier)
    {
        string result = "";
        for (char c : data) {
            for (int i = 0; i < multiplier; i++) {
                result += c;

            }
        }
        return TheStrings(result);
    }
};

int main()
    {
    TheStrings CB1;
	TheStrings CB2("Hi");
    TheStrings temp("Friend");
    TheStrings CB3 = temp;

    CB3 = CB3 * 2;
	CB1 = CB2 + CB3;

	cout << "CB1 res: " << CB1.getData() << "\n" << "CB1 Length: " << CB1.GetLength() << endl;
	cout << "CB3 res: " << CB3.getData() << endl;
    
    return 0;
};