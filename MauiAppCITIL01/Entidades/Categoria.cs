using System;
using System.Collections.Generic;
using System.Text;

namespace MauiAppCITILSqlite01.Entidades
{
    public class Categoria
    {
        public int Id { get; set; }                 // PK
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
    }
}
