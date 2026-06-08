namespace Microsoft.Office.Server.Upgrade;

internal class SequenceSqlScripts
{
	internal static string DropObjects = "\r\n            DECLARE c CURSOR STATIC FOR\r\n\t\t\t\tSELECT sysobjects.name, sysobjects.type \r\n\t\t\t\tfrom sysobjects\r\n\t\t\t\twhere (sysobjects.type = 'FN') OR\r\n\t\t\t\t\t\t(sysobjects.type = 'IF') OR\r\n\t\t\t\t\t\t(sysobjects.type = 'TR') OR\r\n\t\t\t\t\t\t(sysobjects.type = 'P')\r\n\t\t\tDECLARE @objname sysname, @objtype char(2), @query NVARCHAR(256)\r\n\t\t\tOPEN c\r\n\t\t\tWHILE 1 = 1\r\n\t\t\tBEGIN\r\n\t\t\t\tFETCH NEXT FROM c INTO @objname, @objtype \r\n\t\t\t\tIF @@FETCH_STATUS = -1\r\n\t\t\t\t\tBREAK\t\r\n\t\t\t\tIF @@FETCH_STATUS = 0\r\n\t\t\t\tBEGIN\r\n\t\t\t\t\tif (@objtype = 'FN' OR @objtype = 'IF') \r\n\t\t\t\t\t\tSET @query = 'DROP FUNCTION [' +  @objname + ']'\r\n\t\t\t\t\tif (@objtype = 'TR') \r\n\t\t\t\t\t\tSET @query = 'DROP TRIGGER [' +  @objname + ']'\r\n\t\t\t\t\tif (@objtype = 'P') \r\n\t\t\t\t\t\tSET @query = 'DROP PROCEDURE [' +  @objname + ']'\r\n\t\t\t\t\tEXEC sp_executesql @query\r\n\t\t\t\tEND\r\n\t\t\tEND\r\n\t\t\tCLOSE c\r\n\t\t\tDEALLOCATE c\r\n\t\t\tGO\r\n\t\t\t";
}
