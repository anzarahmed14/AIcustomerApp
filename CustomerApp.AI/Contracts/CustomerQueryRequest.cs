using System;
using System.Collections.Generic;
using System.Text;

namespace CustomerApp.AI.Contracts
{
    public sealed record CustomerQueryRequest( string? CustomerName,   string? CustomerEmail );
}
