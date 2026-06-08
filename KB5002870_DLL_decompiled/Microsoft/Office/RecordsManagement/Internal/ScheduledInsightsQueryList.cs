using System.Collections.Generic;

namespace Microsoft.Office.RecordsManagement.Internal;

public static class ScheduledInsightsQueryList
{
	public static readonly Dictionary<string, string> QueryList = new Dictionary<string, string>
	{
		{ "WorkloadSize", "{0}" },
		{ "NDA", "{0} AND (NDA OR Non Disclosure Agreement AND (FileExtension:doc* OR FileExtension:pdf))" },
		{ "ACP", "{0} AND (ACP OR Attorney Client Privilege* OR AC Privilege)" },
		{ "CADFiles", "{0} AND (FileExtension:3DXML OR FileExtension:ACIS OR FileExtension:ARC OR FileExtension:ASM OR FileExtension:CAT* OR FileExtension:CGR OR FileExtension:DW* OR FileExtension:DX* OR FileExtension:EDRW OR FileExtension:IAM OR FileExtension:IGES OR FileExtension:IGS OR FileExtension:IPT OR FileExtension:JT OR FileExtension:MF1 OR FileExtension:NEU OR FileExtension:PAR OR FileExtension:PKG OR FileExtension:PRC OR FileExtension:PRT OR FileExtension:PSM OR FileExtension:PWD OR FileExtension:SLD* OR FileExtension:STEP OR FileExtension:STL OR FileExtension:STP OR FileExtension:U3D OR FileExtension:UNV OR FileExtension:VRML OR FileExtension:WRL OR FileExtension:X_* OR FileExtension:XAS OR FileExtension:XMT* OR FileExtension:XPR)" },
		{ "VideoFiles", "{0} AND (FileExtension:AVCHD OR FileExtension:AVI OR FileExtension:FLV OR FileExtension:MOV OR FileExtension:MP2V OR FileExtension:MP4 OR FileExtension:MP4V OR FileExtension:MPE OR FileExtension:MPEG OR FileExtension:MPEG1 OR FileExtension:MPEG2 OR FileExtension:MPEG4 OR FileExtension:MPG OR FileExtension:MPG2 OR FileExtension:MPG4 OR FileExtension:WMV OR FileExtension:XMV)" },
		{ "SoftwareDevelopmentFiles", "{0} AND (FileExtension:asax OR FileExtension:asm  OR FileExtension:asp* OR FileExtension:bat OR FileExtension:config OR FileExtension:cs OR FileExtension:css OR FileExtension:disco OR FileExtension:htm* OR FileExtension:inc OR FileExtension:jad OR FileExtension:java OR FileExtension:js* OR FileExtension:lib OR FileExtension:o OR FileExtension:php OR FileExtension:rc OR FileExtension:resx OR FileExtension:rpt OR FileExtension:rss OR FileExtension:scpt OR FileExtension:src OR FileExtension:vb* OR FileExtension:wsf OR FileExtension:xcodeproj OR FileExtension:xml OR FileExtension:xsd OR FileExtension:xsl*)" },
		{ "AudioFiles", "{0} AND (FileExtension:MP3 OR FileExtension:WMA OR FileExtension:WAV OR FileExtension:RA OR FileExtension:RAM OR FileExtension:RM OR FileExtension:MID OR FileExtension:OGG OR FileExtension:AIFF OR FileExtension:PCM OR FileExtension:AAC OR FileExtension:FLAC OR FileExtension:ALAC)" },
		{ "ImageFiles", "{0} AND (FileExtension:JPEG OR FileExtension:GIF OR FileExtension:TIF* OR FileExtension:BMP OR FileExtension:PNG OR FileExtension:RAW OR FileExtension:PSD OR FileExtension:PSP OR FileExtension:JPG OR FileExtension:EXIF OR FileExtension:PPM OR FileExtension:PGM OR FileExtension:PBM OR FileExtension:PNM OR FileExtension:WEBP)" }
	};
}
