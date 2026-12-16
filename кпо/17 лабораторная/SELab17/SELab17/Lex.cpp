#include "stdafx.h"
#include "FST.h"
#include "Lex.h"
#include "Error.h"
#include <cstring>
#include <string>
#include <vector>
#include <stdexcept>

namespace Lexer
{
	FST::FST typeInteger((char*)"", 8,
		FST::NODE(1, FST::RELATION('i', 1)),
		FST::NODE(1, FST::RELATION('n', 2)),
		FST::NODE(1, FST::RELATION('t', 3)),
		FST::NODE(1, FST::RELATION('e', 4)),
		FST::NODE(1, FST::RELATION('g', 5)),
		FST::NODE(1, FST::RELATION('e', 6)),
		FST::NODE(1, FST::RELATION('r', 7)),
		FST::NODE()
	);

	FST::FST typeString((char*)"", 7,
		FST::NODE(1, FST::RELATION('s', 1)),
		FST::NODE(1, FST::RELATION('t', 2)),
		FST::NODE(1, FST::RELATION('r', 3)),
		FST::NODE(1, FST::RELATION('i', 4)),
		FST::NODE(1, FST::RELATION('n', 5)),
		FST::NODE(1, FST::RELATION('g', 6)),
		FST::NODE()
	);

	FST::FST typeFunction((char*)"", 9,
		FST::NODE(1, FST::RELATION('f', 1)),
		FST::NODE(1, FST::RELATION('u', 2)),
		FST::NODE(1, FST::RELATION('n', 3)),
		FST::NODE(1, FST::RELATION('c', 4)),
		FST::NODE(1, FST::RELATION('t', 5)),
		FST::NODE(1, FST::RELATION('i', 6)),
		FST::NODE(1, FST::RELATION('o', 7)),
		FST::NODE(1, FST::RELATION('n', 8)),
		FST::NODE()
	);

	FST::FST typeDeclare((char*)"", 8,
		FST::NODE(1, FST::RELATION('d', 1)),
		FST::NODE(1, FST::RELATION('e', 2)),
		FST::NODE(1, FST::RELATION('c', 3)),
		FST::NODE(1, FST::RELATION('l', 4)),
		FST::NODE(1, FST::RELATION('a', 5)),
		FST::NODE(1, FST::RELATION('r', 6)),
		FST::NODE(1, FST::RELATION('e', 7)),
		FST::NODE()
	);

	FST::FST typeReturn((char*)"", 7,
		FST::NODE(1, FST::RELATION('r', 1)),
		FST::NODE(1, FST::RELATION('e', 2)),
		FST::NODE(1, FST::RELATION('t', 3)),
		FST::NODE(1, FST::RELATION('u', 4)),
		FST::NODE(1, FST::RELATION('r', 5)),
		FST::NODE(1, FST::RELATION('n', 6)),
		FST::NODE()
	);

	FST::FST typeMain((char*)"", 5,
		FST::NODE(1, FST::RELATION('m', 1)),
		FST::NODE(1, FST::RELATION('a', 2)),
		FST::NODE(1, FST::RELATION('i', 3)),
		FST::NODE(1, FST::RELATION('n', 4)),
		FST::NODE()
	);

	FST::FST typePrint((char*)"", 6,
		FST::NODE(1, FST::RELATION('p', 1)),
		FST::NODE(1, FST::RELATION('r', 2)),
		FST::NODE(1, FST::RELATION('i', 3)),
		FST::NODE(1, FST::RELATION('n', 4)),
		FST::NODE(1, FST::RELATION('t', 5)),
		FST::NODE()
	);

	FST::FST typeIdentificator((char*)"", 2,
		FST::NODE(52,
			FST::RELATION('a', 0), FST::RELATION('b', 0), FST::RELATION('c', 0), FST::RELATION('d', 0),
			FST::RELATION('e', 0), FST::RELATION('f', 0), FST::RELATION('g', 0), FST::RELATION('h', 0),
			FST::RELATION('i', 0), FST::RELATION('j', 0), FST::RELATION('k', 0), FST::RELATION('l', 0),
			FST::RELATION('m', 0), FST::RELATION('n', 0), FST::RELATION('o', 0), FST::RELATION('p', 0),
			FST::RELATION('q', 0), FST::RELATION('r', 0), FST::RELATION('s', 0), FST::RELATION('t', 0),
			FST::RELATION('u', 0), FST::RELATION('v', 0), FST::RELATION('w', 0), FST::RELATION('x', 0),
			FST::RELATION('y', 0), FST::RELATION('z', 0),
			FST::RELATION('a', 1), FST::RELATION('b', 1), FST::RELATION('c', 1), FST::RELATION('d', 1),
			FST::RELATION('e', 1), FST::RELATION('f', 1), FST::RELATION('g', 1), FST::RELATION('h', 1),
			FST::RELATION('i', 1), FST::RELATION('j', 1), FST::RELATION('k', 1), FST::RELATION('l', 1),
			FST::RELATION('m', 1), FST::RELATION('n', 1), FST::RELATION('o', 1), FST::RELATION('p', 1),
			FST::RELATION('q', 1), FST::RELATION('r', 1), FST::RELATION('s', 1), FST::RELATION('t', 1),
			FST::RELATION('u', 1), FST::RELATION('v', 1), FST::RELATION('w', 1), FST::RELATION('x', 1),
			FST::RELATION('y', 1), FST::RELATION('z', 1)
		),
		FST::NODE()
	);

	FST::FST typeNumbLiteral((char*)"", 3,
		FST::NODE(11,
			FST::RELATION('-', 1),
			FST::RELATION('0', 2), FST::RELATION('1', 2), FST::RELATION('2', 2), FST::RELATION('3', 2), FST::RELATION('4', 2),
			FST::RELATION('5', 2), FST::RELATION('6', 2), FST::RELATION('7', 2), FST::RELATION('8', 2), FST::RELATION('9', 2)),
		FST::NODE(10,
			FST::RELATION('0', 2), FST::RELATION('1', 2), FST::RELATION('2', 2), FST::RELATION('3', 2), FST::RELATION('4', 2),
			FST::RELATION('5', 2), FST::RELATION('6', 2), FST::RELATION('7', 2), FST::RELATION('8', 2), FST::RELATION('9', 2)),
		FST::NODE(10,
			FST::RELATION('0', 2), FST::RELATION('1', 2), FST::RELATION('2', 2), FST::RELATION('3', 2), FST::RELATION('4', 2),
			FST::RELATION('5', 2), FST::RELATION('6', 2), FST::RELATION('7', 2), FST::RELATION('8', 2), FST::RELATION('9', 2))
	);

	FST::NODE makeStrBody()
	{
		FST::NODE n;
		n.relations = new FST::RELATION[256];
		n.n_relation = 0;
		for (int c = 1; c < 256; c++)
			if (c != '\'')
				n.relations[n.n_relation++] = FST::RELATION((char)c, 1);
		n.relations[n.n_relation++] = FST::RELATION('\'', 2);
		return n;
	}

	FST::FST typeStrLiteral((char*)"", 3,
		FST::NODE(1, FST::RELATION('\'', 1)),
		makeStrBody(),
		FST::NODE()
	);

	struct Token
	{
		std::string text;
		int line;
		int col;
	};

	bool check(const std::string& s, FST::FST fst)
	{
		std::vector<char> buf(s.begin(), s.end());
		buf.push_back('\0');
		fst.string = buf.data();
		fst.position = -1;
		fst.rstates = new short[fst.nstates];
		memset(fst.rstates, 0xff, sizeof(short) * fst.nstates);
		fst.rstates[0] = 0;

		bool result = FST::execute(fst);
		delete[] fst.rstates;
		return result;
	}

	void addLex(LT::LexTable& lextable, char lexema, int line, int idxTI = (int)LT_TI_NULLIDX)
	{
		LT::Entry e;
		e.lexema[0] = lexema;
		e.sn = line;
		e.idxTI = idxTI;
		LT::Add(lextable, e);
	}

	std::string nameOf(const IT::Entry& e)
	{
		return std::string(e.id, strnlen(e.id, ID_MAXSIZE));
	}

	IT::Entry makeEntry(const std::string& name, IT::IDDATATYPE dt, IT::IDTYPE t, int firstLE)
	{
		IT::Entry e;
		memset(&e, 0, sizeof(e));	
		size_t n = name.size() < (size_t)ID_MAXSIZE ? name.size() : (size_t)ID_MAXSIZE;
		memcpy(e.id, name.c_str(), n);
		e.idxfirstLE = firstLE;
		e.iddatatype = dt;
		e.idtype = t;
		return e;
	}

	int addId(IT::IdTable& t, std::vector<std::string>& scopes, const IT::Entry& e, const std::string& scope)
	{
		IT::Add(t, e);
		scopes.push_back(scope);
		return t.size - 1;
	}

	int findId(IT::IdTable& t, const std::vector<std::string>& scopes, const std::string& name, const std::string& scope)
	{
		for (int i = 0; i < t.size; i++)
			if (t.table[i].idtype != IT::L && scopes[i] == scope && nameOf(t.table[i]) == name)
				return i;
		return -1;
	}

	int findIntLit(IT::IdTable& t, int v)
	{
		for (int i = 0; i < t.size; i++)
			if (t.table[i].idtype == IT::L && t.table[i].iddatatype == IT::INT && t.table[i].value.vint == v)
				return i;
		return -1;
	}

	int findStrLit(IT::IdTable& t, const std::string& v)
	{
		for (int i = 0; i < t.size; i++)
			if (t.table[i].idtype == IT::L && t.table[i].iddatatype == IT::STR &&
				std::string(t.table[i].value.vstr.str, (unsigned char)t.table[i].value.vstr.len) == v)
				return i;
		return -1;
	}

	bool minusIsSign(const std::vector<Token>& words)
	{
		if (words.empty()) return true;
		const std::string& p = words.back().text;
		if (p == ")") return false;
		unsigned char c = (unsigned char)p[0];
		if (c == '\'' || (c >= '0' && c <= '9')) return false;
		if (c == '-' && p.size() > 1) return false;
		if (c >= 'a' && c <= 'z') return p == "return" || p == "print";
		return true;
	}

	void Run(LT::LexTable& lextable, IT::IdTable& idtable, In::IN in, Parm::PARM parm)
	{
		int lineNumber = 1;
		int colNumber = 1;
		int tokStartCol = 1;
		std::string bufWord = "";
		bool fCo = true;			

		std::vector<Token> words;

		auto flush = [&]()
			{
				if (!bufWord.empty())
				{
					words.push_back({ bufWord, lineNumber, tokStartCol });
					bufWord = "";
				}
			};

		//разбиение текста на слова
		for (int i = 0; in.text[i] != '\0'; i++)
		{
			unsigned char ch = in.text[i];

			if (fCo && (ch == '|' || ch == '\n'))
			{
				flush();
				lineNumber++;
				colNumber = 1;
				continue;
			}
			if (ch == '\r') continue;

			if (bufWord.empty()) tokStartCol = colNumber;

			if (ch == '\'' && fCo)
			{
				flush();
				tokStartCol = colNumber;
				fCo = false;
				bufWord += (char)ch;
			}
			else if (ch == '\'' && !fCo)
			{
				bufWord += (char)ch;
				flush();
				fCo = true;
			}
			else if (!fCo)
			{
				bufWord += (char)ch;
			}
			else if (ch == ' ' || ch == '\t')
			{
				flush();
			}
			else if (ch == ',' || ch == ';' || ch == '{' || ch == '}' ||
				ch == '(' || ch == ')' || ch == '*' || ch == '/' ||
				ch == '+' || ch == '-' || ch == '=')
			{
				flush();
				if (ch == '-' && minusIsSign(words) && in.text[i + 1] >= '0' && in.text[i + 1] <= '9')
				{
					tokStartCol = colNumber;		
					bufWord += '-';
				}
				else
					words.push_back({ std::string(1, (char)ch), lineNumber, colNumber });
			}
			else
			{
				bufWord += (char)ch;
			}
			colNumber++;
		}
		flush();

		//распознавание слов, заполнение ТЛ и ТИ
		std::vector<std::string> scopes;		
		std::string currentScope = "";
		std::string paramScope = "";
		std::string pendingBody = "";
		bool inParams = false;
		bool expectParams = false;
		int literalCounter = 0;
		int mainCount = 0;

		for (size_t i = 0; i < words.size(); i++)
		{
			std::string lex = words[i].text;

			if (check(lex, typeInteger))
			{
				addLex(lextable, LEX_INTEGER, words[i].line);
			}
			else if (check(lex, typeString))
			{
				addLex(lextable, LEX_STRING, words[i].line);
			}
			else if (check(lex, typeFunction))
			{
				addLex(lextable, LEX_FUNCTION, words[i].line);
			}
			else if (check(lex, typeDeclare))
			{
				addLex(lextable, LEX_DECLARE, words[i].line);
			}
			else if (check(lex, typePrint))
			{
				addLex(lextable, LEX_PRINT, words[i].line);
			}
			else if (check(lex, typeReturn))
			{
				addLex(lextable, LEX_RETURN, words[i].line);
			}
			else if (check(lex, typeMain))
			{
				if (++mainCount > 1)
					throw ERROR_THROW_IN(126, words[i].line, words[i].col);
				addLex(lextable, LEX_MAIN, words[i].line);
				currentScope = "main";
			}
			else if (lex == "{")
			{
				addLex(lextable, LEX_LEFTBRACE, words[i].line);
				if (!pendingBody.empty())
				{
					currentScope = pendingBody;
					pendingBody = "";
				}
			}
			else if (lex == "}")
			{
				addLex(lextable, LEX_BRACELET, words[i].line);
				currentScope = "";
			}
			else if (lex == "(")
			{
				addLex(lextable, LEX_LEFTHESIS, words[i].line);
				if (expectParams)
				{
					inParams = true;
					expectParams = false;
				}
			}
			else if (lex == ")")
			{
				addLex(lextable, LEX_RiGHTHESIS, words[i].line);
				inParams = false;
			}
			else if (lex == ";") addLex(lextable, LEX_SEMICOLON, words[i].line);
			else if (lex == ",") addLex(lextable, LEX_COMMA, words[i].line);
			else if (lex == "+") addLex(lextable, LEX_PLUS, words[i].line);
			else if (lex == "-") addLex(lextable, LEX_MINUS, words[i].line);
			else if (lex == "*") addLex(lextable, LEX_STAR, words[i].line);
			else if (lex == "/") addLex(lextable, LEX_DIRSLASH, words[i].line);
			else if (lex == "=") addLex(lextable, LEX_ASSIGN, words[i].line);

			else if (check(lex, typeIdentificator))
			{
				std::string finalId = lex.substr(0, ID_MAXSIZE);		

				bool prevIsType = (i >= 1 && (words[i - 1].text == "integer" || words[i - 1].text == "string"));
				IT::IDDATATYPE iddatatype = (i >= 1 && words[i - 1].text == "string") ? IT::STR : IT::INT;
				int idx = -1;

				if (i >= 1 && words[i - 1].text == "function")			
				{
					bool isDeclare = (i >= 3 && words[i - 3].text == "declare");
					iddatatype = (i >= 2 && words[i - 2].text == "string") ? IT::STR : IT::INT;

					if (findId(idtable, scopes, finalId, currentScope) >= 0)
						throw ERROR_THROW_IN(122, words[i].line, words[i].col);

					idx = addId(idtable, scopes, makeEntry(finalId, iddatatype, IT::F, lextable.size), currentScope);
					paramScope = finalId;
					expectParams = true;
					if (!isDeclare) pendingBody = finalId;				
				}
				else if (inParams && prevIsType)						
				{
					if (findId(idtable, scopes, finalId, paramScope) >= 0)
						throw ERROR_THROW_IN(122, words[i].line, words[i].col);

					idx = addId(idtable, scopes, makeEntry(finalId, iddatatype, IT::P, lextable.size), paramScope);
				}
				else if (prevIsType && i >= 2 && words[i - 2].text == "declare")					{
					if (findId(idtable, scopes, finalId, currentScope) >= 0)
						throw ERROR_THROW_IN(122, words[i].line, words[i].col);

					idx = addId(idtable, scopes, makeEntry(finalId, iddatatype, IT::V, lextable.size), currentScope);
				}
				else													
				{
					idx = findId(idtable, scopes, finalId, currentScope);
					if (idx < 0) idx = findId(idtable, scopes, finalId, "");
					if (idx < 0)
						throw ERROR_THROW_IN(121, words[i].line, words[i].col);
				}

				addLex(lextable, LEX_ID, words[i].line, idx);
			}

			//строковый литерал
			else if (check(lex, typeStrLiteral))
			{
				std::string val = lex.substr(1, lex.length() - 2);

				if (val.length() > (size_t)(TI_STR_MAXSIZE - 1))		
					throw ERROR_THROW_IN(124, words[i].line, words[i].col);

				int idx = findStrLit(idtable, val);
				if (idx < 0)
				{
					IT::Entry ent = makeEntry("L" + std::to_string(literalCounter++), IT::STR, IT::L, lextable.size);
					ent.value.vstr.len = (char)val.length();
					memcpy(ent.value.vstr.str, val.c_str(), val.length());
					idx = addId(idtable, scopes, ent, "");
				}
				addLex(lextable, LEX_LITERAL, words[i].line, idx);
			}

			//числовой литерал
			else if (check(lex, typeNumbLiteral))
			{
				long long val = 0;
				try
				{
					val = std::stoll(lex);
				}
				catch (const std::out_of_range&)
				{
					throw ERROR_THROW_IN(123, words[i].line, words[i].col);
				}
				if (val < -2147483648LL || val > 2147483647LL)			
					throw ERROR_THROW_IN(123, words[i].line, words[i].col);

				int idx = findIntLit(idtable, (int)val);
				if (idx < 0)
				{
					IT::Entry ent = makeEntry("L" + std::to_string(literalCounter++), IT::INT, IT::L, lextable.size);
					ent.value.vint = (int)val;
					idx = addId(idtable, scopes, ent, "");
				}
				addLex(lextable, LEX_LITERAL, words[i].line, idx);
			}
			else
			{
				throw ERROR_THROW_IN(120, words[i].line, words[i].col);
			}
		}

		if (mainCount == 0)
			throw ERROR_THROW(125);
	}
}