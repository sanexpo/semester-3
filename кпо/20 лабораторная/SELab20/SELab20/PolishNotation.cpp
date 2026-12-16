#include "stdafx.h"
#include "PolishNotation.h"
#include <iomanip>
#include <iostream>
#include <stack>

int getPriority(char sign)
{
    if (sign == '+' || sign == '-')
        return 2;
    if (sign == '*' || sign == '/')
        return 3;
    return 0;
}

void printLexeme(const LT::Entry& entry)
{
    std::cout << (entry.operation ? entry.operation : entry.lexema[0]);
    if (entry.lexema[0] == LEX_AT)
        std::cout << entry.arity;
}

bool PolishNotation(int lextable_pos, LT::LexTable& lextable, IT::IdTable& idtable)
{
    if (lextable_pos < 0 || lextable_pos >= lextable.size)
        return false;

    std::stack<LT::Entry> operators;
    std::vector<LT::Entry> postfix;
    bool expectOperand = true;
    int end = lextable_pos;

    for (; end < lextable.size && lextable.table[end].lexema[0] != LEX_SEMICOLON; ++end)
    {
        LT::Entry cur = lextable.table[end];
        char code = cur.lexema[0];
        if (code == LEX_ID || code == LEX_LITERAL)
        {
            if (!expectOperand)
                return false;
            if (code == LEX_ID && end + 1 < lextable.size && lextable.table[end + 1].lexema[0] == LEX_LEFTHESIS)
            {
                if (cur.idxTI < 0 || cur.idxTI >= idtable.size || idtable.table[cur.idxTI].idtype != IT::F)
                    return false;
                operators.push(cur);
            }
            else
            {
                postfix.push_back(cur);
                expectOperand = false;
            }
        }
        else if (code == LEX_LEFTHESIS)
        {
            if (!expectOperand)
                return false;
            if (!operators.empty() && operators.top().lexema[0] == LEX_ID)
                cur.arity = 1;
            operators.push(cur);
        }
        else if (code == LEX_COMMA || code == LEX_RiGHTHESIS)
        {
            if (expectOperand)
                return false;
            while (!operators.empty() && getPriority(operators.top().operation) > 0)
            {
                postfix.push_back(operators.top());
                operators.pop();
            }
            if (operators.empty() || operators.top().lexema[0] != LEX_LEFTHESIS)
                return false;
            if (code == LEX_COMMA)
            {
                if (operators.top().arity == 0)
                    return false;
                ++operators.top().arity;
                expectOperand = true;
            }
            else
            {
                int arity = operators.top().arity;
                operators.pop();
                if (arity > 0)
                {
                    LT::Entry marker{};
                    marker.lexema[0] = LEX_AT;
                    marker.sn = cur.sn;
                    marker.idxTI = (int)LT_TI_NULLIDX;
                    marker.arity = arity;
                    postfix.push_back(marker);
                    postfix.push_back(operators.top());
                    operators.pop();
                }
            }
        }
        else
        {
            int priority = getPriority(cur.operation);
            if (expectOperand || priority == 0)
                return false;
            while (!operators.empty() && getPriority(operators.top().operation) >= priority)
            {
                postfix.push_back(operators.top());
                operators.pop();
            }
            operators.push(cur);
            expectOperand = true;
        }
    }

    if (end == lextable.size || expectOperand)
        return false;
    while (!operators.empty())
    {
        if (getPriority(operators.top().operation) == 0)
            return false;
        postfix.push_back(operators.top());
        operators.pop();
    }

    LT::Entry semicolon = lextable.table[end];
    int position = lextable_pos;
    for (const LT::Entry& entry : postfix)
    {
        lextable.table[position++] = entry;
        printLexeme(entry);
    }
    lextable.table[position++] = semicolon;
    for (; position <= end; ++position)
    {
        LT::Entry filler{};
        filler.lexema[0] = LEX_FILL;
        filler.sn = lextable.table[position].sn;
        filler.idxTI = (int)LT_TI_NULLIDX;
        lextable.table[position] = filler;
    }
    std::cout << ";\n";
    return true;
}

std::vector<int> FindExpressions(const LT::LexTable& lextable)
{
    std::vector<int> positions;
    for (int i = 0; i + 1 < lextable.size; ++i)
    {
        char code = lextable.table[i].lexema[0];
        if (code == LEX_ASSIGN || code == LEX_RETURN || code == LEX_PRINT)
            positions.push_back(i + 1);
    }
    return positions;
}

void PrintLexTable(const LT::LexTable& lextable)
{
    int line = -1;
    for (int i = 0; i < lextable.size && lextable.table[i].lexema[0] != '$'; ++i)
    {
        const LT::Entry& entry = lextable.table[i];
        if (entry.sn != line)
        {
            line = entry.sn;
            std::cout << '\n' << std::right << std::setw(2) << std::setfill('0') << line << ' ' << std::setfill(' ');
        }
        printLexeme(entry);
    }
    std::cout << '\n';
}
