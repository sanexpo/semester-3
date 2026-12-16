#pragma once
#include <vector>
#include "LT.h"
#include "IT.h"

bool PolishNotation(int lextable_pos, LT::LexTable& lextable, IT::IdTable& idtable);
std::vector<int> FindExpressions(const LT::LexTable& lextable);
void PrintLexTable(const LT::LexTable& lextable);
