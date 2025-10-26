grammar LabCalculator;

options {
  language = CSharp;
}

/*
 Parser rules
*/
compileUnit : expression EOF ;

expression
    : LPAREN expression RPAREN                             #ParenthesizedExpr
    | functionCall                                         #FunctionCallExpr
    | NUMBER                                               #NumberExpr
    | IDENTIFIER                                           #IdentifierExpr
    | expression EXPONENT expression                       #ExponentialExpr
    | expression op=(MULTIPLY | DIVIDE) expression         #MultiplicativeExpr
    | expression op=(ADD | SUBTRACT) expression            #AdditiveExpr
    | NOT expression                                       #NotExpr
    | expression comp=(EQ | LT | GT | LE | GE | NEQ) expression #ComparisonExpr
    ;

/* function call with comma-separated expressions */
functionCall
    : IDENTIFIER LPAREN exprList? RPAREN
    ;

exprList
    : expression (COMMA expression)*
    ;

/*
 Lexer rules
*/
NUMBER     : INT ('.' INT)? ;
IDENTIFIER : [A-Za-z]+ [1-9] [0-9]* ; // e.g. A1, B12 (cell-like) — можна змінити, якщо треба інші імена

INT        : [0-9]+ ;

EXPONENT   : '^' ;
MULTIPLY   : '*' ;
DIVIDE     : '/' ;
SUBTRACT   : '-' ;
ADD        : '+' ;
LPAREN     : '(' ;
RPAREN     : ')' ;
COMMA      : ',' ;

/* comparisons */
EQ         : '=' ;
LT         : '<' ;
GT         : '>' ;
LE         : '<=' ;
GE         : '>=' ;
NEQ        : '<>' ;

/* logical */
NOT        : 'not' ;

/* whitespace */
WS         : [ \t\r\n]+ -> channel(HIDDEN) ;
