#pragma once
#include "LT.h"
#include "IT.h"
#include "In.h"
#include "Parm.h"

namespace Lexer
{
    void Run(LT::LexTable& lextable, IT::IdTable& idtable, In::IN in, Parm::PARM parm);
}