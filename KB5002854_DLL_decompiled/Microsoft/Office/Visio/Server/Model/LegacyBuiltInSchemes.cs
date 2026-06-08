using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal static class LegacyBuiltInSchemes
{
	internal static List<LegacyColorScheme> CreateBuiltInColorSchemes()
	{
		List<LegacyColorScheme> list = new List<LegacyColorScheme>();
		Color[] colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(150, 175, 207),
			Color.FromRgb(191, 206, 225),
			Color.FromRgb(31, 71, 125),
			Color.FromRgb(31, 71, 125),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(192, 80, 70),
			Color.FromRgb(157, 187, 97),
			Color.FromRgb(171, 154, 192),
			Color.FromRgb(75, 172, 198),
			Color.FromRgb(245, 157, 86),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsNone", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(234, 234, 234),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(192, 192, 192),
			Color.FromRgb(221, 221, 221),
			Color.FromRgb(192, 192, 192),
			Color.FromRgb(178, 178, 178),
			Color.FromRgb(150, 150, 150),
			Color.FromRgb(128, 128, 128),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsMonochrome", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(154, 179, 209),
			Color.FromRgb(196, 210, 227),
			Color.FromRgb(31, 73, 125),
			Color.FromRgb(31, 73, 125),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(206, 121, 119),
			Color.FromRgb(165, 192, 107),
			Color.FromRgb(171, 154, 192),
			Color.FromRgb(105, 187, 207),
			Color.FromRgb(248, 156, 82),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsOffice", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(160, 191, 216),
			Color.FromRgb(187, 208, 225),
			Color.FromRgb(105, 84, 75),
			Color.FromRgb(119, 95, 85),
			Color.FromRgb(130, 112, 104),
			Color.FromRgb(221, 128, 71),
			Color.FromRgb(165, 171, 129),
			Color.FromRgb(216, 178, 92),
			Color.FromRgb(123, 167, 157),
			Color.FromRgb(150, 140, 140),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsMedian", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(106, 197, 219),
			Color.FromRgb(140, 210, 227),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(235, 116, 122),
			Color.FromRgb(240, 142, 89),
			Color.FromRgb(114, 156, 214),
			Color.FromRgb(138, 158, 206),
			Color.FromRgb(185, 111, 128),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsConcourse", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(111, 187, 206),
			Color.FromRgb(160, 209, 222),
			Color.FromRgb(79, 39, 28),
			Color.FromRgb(79, 39, 28),
			Color.FromRgb(126, 108, 103),
			Color.FromRgb(253, 192, 34),
			Color.FromRgb(221, 104, 104),
			Color.FromRgb(159, 189, 98),
			Color.FromRgb(208, 120, 55),
			Color.FromRgb(118, 138, 184),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsSolstice", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(143, 182, 194),
			Color.FromRgb(168, 199, 208),
			Color.FromRgb(59, 59, 59),
			Color.FromRgb(59, 59, 59),
			Color.FromRgb(171, 171, 173),
			Color.FromRgb(237, 203, 12),
			Color.FromRgb(159, 156, 177),
			Color.FromRgb(157, 172, 138),
			Color.FromRgb(171, 160, 133),
			Color.FromRgb(151, 156, 164),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsTechnic", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(165, 181, 146),
			Color.FromRgb(192, 203, 180),
			Color.FromRgb(68, 77, 38),
			Color.FromRgb(68, 77, 38),
			Color.FromRgb(68, 77, 38),
			Color.FromRgb(243, 164, 71),
			Color.FromRgb(231, 188, 41),
			Color.FromRgb(208, 146, 167),
			Color.FromRgb(156, 133, 192),
			Color.FromRgb(128, 158, 194),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsPaper", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(149, 185, 152),
			Color.FromRgb(173, 201, 175),
			Color.FromRgb(103, 106, 85),
			Color.FromRgb(103, 106, 85),
			Color.FromRgb(134, 138, 111),
			Color.FromRgb(176, 204, 176),
			Color.FromRgb(168, 205, 215),
			Color.FromRgb(192, 190, 175),
			Color.FromRgb(206, 197, 151),
			Color.FromRgb(232, 183, 183),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsFoundry", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(202, 184, 111),
			Color.FromRgb(220, 205, 146),
			Color.FromRgb(82, 80, 86),
			Color.FromRgb(92, 90, 97),
			Color.FromRgb(125, 123, 130),
			Color.FromRgb(160, 180, 137),
			Color.FromRgb(116, 183, 205),
			Color.FromRgb(117, 146, 213),
			Color.FromRgb(133, 115, 204),
			Color.FromRgb(183, 138, 196),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsApex", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(238, 175, 81),
			Color.FromRgb(242, 193, 121),
			Color.FromRgb(78, 59, 48),
			Color.FromRgb(78, 59, 48),
			Color.FromRgb(116, 88, 71),
			Color.FromRgb(187, 132, 111),
			Color.FromRgb(185, 146, 136),
			Color.FromRgb(195, 152, 109),
			Color.FromRgb(169, 158, 129),
			Color.FromRgb(211, 149, 86),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsTrek", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(240, 173, 0),
			Color.FromRgb(255, 199, 51),
			Color.FromRgb(90, 99, 120),
			Color.FromRgb(90, 99, 120),
			Color.FromRgb(90, 99, 120),
			Color.FromRgb(96, 181, 204),
			Color.FromRgb(230, 108, 125),
			Color.FromRgb(107, 183, 109),
			Color.FromRgb(232, 134, 81),
			Color.FromRgb(198, 72, 71),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsModule", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(251, 148, 79),
			Color.FromRgb(255, 173, 119),
			Color.FromRgb(87, 95, 109),
			Color.FromRgb(87, 95, 109),
			Color.FromRgb(122, 131, 143),
			Color.FromRgb(140, 169, 223),
			Color.FromRgb(233, 114, 92),
			Color.FromRgb(243, 209, 75),
			Color.FromRgb(181, 191, 217),
			Color.FromRgb(138, 142, 149),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsOriel", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(248, 148, 48),
			Color.FromRgb(250, 176, 103),
			Color.FromRgb(50, 50, 50),
			Color.FromRgb(50, 50, 50),
			Color.FromRgb(98, 98, 98),
			Color.FromRgb(206, 89, 119),
			Color.FromRgb(115, 166, 196),
			Color.FromRgb(125, 174, 115),
			Color.FromRgb(141, 118, 165),
			Color.FromRgb(189, 151, 94),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsAspect", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(237, 116, 75),
			Color.FromRgb(241, 146, 114),
			Color.FromRgb(105, 100, 100),
			Color.FromRgb(105, 100, 100),
			Color.FromRgb(105, 100, 100),
			Color.FromRgb(221, 100, 83),
			Color.FromRgb(167, 156, 157),
			Color.FromRgb(175, 126, 109),
			Color.FromRgb(152, 109, 109),
			Color.FromRgb(171, 153, 120),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsEquity", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(209, 99, 73),
			Color.FromRgb(225, 154, 136),
			Color.FromRgb(100, 107, 134),
			Color.FromRgb(100, 107, 134),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(204, 180, 0),
			Color.FromRgb(140, 173, 174),
			Color.FromRgb(140, 123, 112),
			Color.FromRgb(143, 176, 140),
			Color.FromRgb(209, 144, 73),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsCivic", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(191, 128, 150),
			Color.FromRgb(209, 165, 181),
			Color.FromRgb(101, 52, 69),
			Color.FromRgb(60, 28, 49),
			Color.FromRgb(32, 32, 32),
			Color.FromRgb(182, 120, 194),
			Color.FromRgb(222, 108, 54),
			Color.FromRgb(249, 193, 138),
			Color.FromRgb(209, 149, 192),
			Color.FromRgb(250, 153, 112),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsOpulent", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(253, 164, 202),
			Color.FromRgb(255, 206, 227),
			Color.FromRgb(98, 0, 39),
			Color.FromRgb(121, 0, 49),
			Color.FromRgb(96, 96, 96),
			Color.FromRgb(255, 74, 147),
			Color.FromRgb(230, 89, 213),
			Color.FromRgb(197, 134, 227),
			Color.FromRgb(105, 166, 248),
			Color.FromRgb(137, 164, 220),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsVerve", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(163, 171, 205),
			Color.FromRgb(181, 186, 206),
			Color.FromRgb(70, 70, 93),
			Color.FromRgb(70, 70, 93),
			Color.FromRgb(111, 111, 132),
			Color.FromRgb(159, 184, 205),
			Color.FromRgb(210, 218, 122),
			Color.FromRgb(250, 218, 122),
			Color.FromRgb(184, 132, 114),
			Color.FromRgb(162, 138, 130),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsOrigin", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(156, 157, 199),
			Color.FromRgb(188, 189, 218),
			Color.FromRgb(68, 68, 68),
			Color.FromRgb(68, 68, 68),
			Color.FromRgb(68, 68, 68),
			Color.FromRgb(151, 199, 204),
			Color.FromRgb(190, 120, 192),
			Color.FromRgb(210, 135, 89),
			Color.FromRgb(181, 124, 87),
			Color.FromRgb(126, 169, 197),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsUrban", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(130, 180, 225),
			Color.FromRgb(145, 198, 247),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(28, 78, 91),
			Color.FromRgb(9, 176, 240),
			Color.FromRgb(14, 214, 224),
			Color.FromRgb(18, 222, 166),
			Color.FromRgb(124, 201, 122),
			Color.FromRgb(171, 197, 95),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsFlow", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(127, 209, 59),
			Color.FromRgb(109, 189, 45),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(78, 91, 111),
			Color.FromRgb(94, 100, 111),
			Color.FromRgb(240, 89, 160),
			Color.FromRgb(254, 184, 10),
			Color.FromRgb(82, 201, 186),
			Color.FromRgb(55, 190, 230),
			Color.FromRgb(142, 162, 210),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsMetro", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(154, 179, 209),
			Color.FromRgb(198, 211, 227),
			Color.FromRgb(31, 73, 125),
			Color.FromRgb(31, 73, 125),
			Color.FromRgb(87, 105, 128),
			Color.FromRgb(207, 122, 120),
			Color.FromRgb(166, 194, 105),
			Color.FromRgb(171, 154, 192),
			Color.FromRgb(105, 187, 207),
			Color.FromRgb(248, 156, 82),
			Color.FromRgb(238, 236, 225)
		};
		list.Add(new LegacyColorScheme("visThemeColorsOfficeLight", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(79, 129, 189),
			Color.FromRgb(65, 114, 173),
			Color.FromRgb(238, 236, 225),
			Color.FromRgb(238, 236, 225),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(192, 80, 77),
			Color.FromRgb(155, 187, 89),
			Color.FromRgb(128, 100, 162),
			Color.FromRgb(75, 172, 198),
			Color.FromRgb(247, 150, 70),
			Color.FromRgb(31, 73, 125)
		};
		list.Add(new LegacyColorScheme("visThemeColorsOfficeDark", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(160, 191, 216),
			Color.FromRgb(187, 208, 225),
			Color.FromRgb(105, 84, 75),
			Color.FromRgb(119, 95, 85),
			Color.FromRgb(130, 112, 104),
			Color.FromRgb(221, 128, 71),
			Color.FromRgb(165, 171, 129),
			Color.FromRgb(216, 178, 92),
			Color.FromRgb(123, 167, 157),
			Color.FromRgb(150, 140, 140),
			Color.FromRgb(235, 221, 195)
		};
		list.Add(new LegacyColorScheme("visThemeColorsMedianLight", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(148, 182, 210),
			Color.FromRgb(119, 162, 196),
			Color.FromRgb(235, 221, 195),
			Color.FromRgb(235, 221, 195),
			Color.FromRgb(31, 73, 125),
			Color.FromRgb(221, 128, 71),
			Color.FromRgb(165, 171, 129),
			Color.FromRgb(216, 178, 92),
			Color.FromRgb(123, 167, 157),
			Color.FromRgb(150, 140, 140),
			Color.FromRgb(119, 95, 85)
		};
		list.Add(new LegacyColorScheme("visThemeColorsMedianDark", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(106, 197, 219),
			Color.FromRgb(140, 210, 227),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(70, 70, 70),
			Color.FromRgb(235, 116, 122),
			Color.FromRgb(240, 142, 89),
			Color.FromRgb(114, 156, 214),
			Color.FromRgb(138, 158, 206),
			Color.FromRgb(185, 111, 128),
			Color.FromRgb(222, 245, 250)
		};
		list.Add(new LegacyColorScheme("visThemeColorsConcourseLight", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(45, 162, 191),
			Color.FromRgb(37, 134, 158),
			Color.FromRgb(222, 245, 250),
			Color.FromRgb(222, 245, 250),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(218, 31, 40),
			Color.FromRgb(235, 100, 27),
			Color.FromRgb(57, 99, 157),
			Color.FromRgb(71, 75, 120),
			Color.FromRgb(125, 60, 74),
			Color.FromRgb(70, 70, 70)
		};
		list.Add(new LegacyColorScheme("visThemeColorsConcourseDark", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(165, 181, 146),
			Color.FromRgb(192, 203, 180),
			Color.FromRgb(68, 77, 38),
			Color.FromRgb(68, 77, 38),
			Color.FromRgb(68, 77, 38),
			Color.FromRgb(243, 164, 71),
			Color.FromRgb(231, 188, 41),
			Color.FromRgb(208, 146, 167),
			Color.FromRgb(156, 133, 192),
			Color.FromRgb(128, 158, 194),
			Color.FromRgb(254, 250, 201)
		};
		list.Add(new LegacyColorScheme("visThemeColorsPaperLight", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(165, 181, 146),
			Color.FromRgb(185, 197, 171),
			Color.FromRgb(254, 250, 201),
			Color.FromRgb(254, 250, 201),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(243, 164, 71),
			Color.FromRgb(231, 188, 41),
			Color.FromRgb(208, 146, 167),
			Color.FromRgb(156, 133, 192),
			Color.FromRgb(128, 158, 194),
			Color.FromRgb(68, 77, 38)
		};
		list.Add(new LegacyColorScheme("visThemeColorsPaperDark", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(149, 185, 152),
			Color.FromRgb(173, 201, 175),
			Color.FromRgb(103, 106, 85),
			Color.FromRgb(103, 106, 85),
			Color.FromRgb(134, 138, 111),
			Color.FromRgb(176, 204, 176),
			Color.FromRgb(168, 205, 215),
			Color.FromRgb(192, 190, 175),
			Color.FromRgb(206, 197, 151),
			Color.FromRgb(232, 183, 183),
			Color.FromRgb(234, 235, 222)
		};
		list.Add(new LegacyColorScheme("visThemeColorsFoundryLight", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(114, 163, 118),
			Color.FromRgb(108, 136, 111),
			Color.FromRgb(234, 235, 222),
			Color.FromRgb(234, 235, 222),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(176, 204, 176),
			Color.FromRgb(168, 205, 215),
			Color.FromRgb(192, 190, 175),
			Color.FromRgb(206, 197, 151),
			Color.FromRgb(232, 183, 183),
			Color.FromRgb(103, 106, 85)
		};
		list.Add(new LegacyColorScheme("visThemeColorsFoundryDark", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(237, 116, 75),
			Color.FromRgb(241, 146, 114),
			Color.FromRgb(105, 100, 100),
			Color.FromRgb(105, 100, 100),
			Color.FromRgb(105, 100, 100),
			Color.FromRgb(221, 100, 83),
			Color.FromRgb(167, 156, 157),
			Color.FromRgb(175, 126, 109),
			Color.FromRgb(152, 109, 109),
			Color.FromRgb(171, 153, 120),
			Color.FromRgb(233, 229, 220)
		};
		list.Add(new LegacyColorScheme("visThemeColorsEquityLight", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(211, 72, 23),
			Color.FromRgb(182, 66, 27),
			Color.FromRgb(233, 229, 220),
			Color.FromRgb(233, 229, 220),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(155, 45, 31),
			Color.FromRgb(145, 132, 133),
			Color.FromRgb(149, 98, 81),
			Color.FromRgb(133, 93, 93),
			Color.FromRgb(162, 142, 106),
			Color.FromRgb(105, 100, 100)
		};
		list.Add(new LegacyColorScheme("visThemeColorsEquityDark", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(253, 164, 202),
			Color.FromRgb(255, 206, 227),
			Color.FromRgb(98, 0, 39),
			Color.FromRgb(121, 0, 49),
			Color.FromRgb(96, 96, 96),
			Color.FromRgb(255, 74, 147),
			Color.FromRgb(230, 89, 213),
			Color.FromRgb(197, 134, 227),
			Color.FromRgb(105, 166, 248),
			Color.FromRgb(137, 164, 220),
			Color.FromRgb(210, 210, 210)
		};
		list.Add(new LegacyColorScheme("visThemeColorsVerveLight", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(255, 56, 140),
			Color.FromRgb(255, 89, 159),
			Color.FromRgb(210, 210, 210),
			Color.FromRgb(210, 210, 210),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(228, 0, 89),
			Color.FromRgb(156, 0, 127),
			Color.FromRgb(104, 0, 127),
			Color.FromRgb(0, 91, 211),
			Color.FromRgb(0, 52, 158),
			Color.FromRgb(102, 102, 102)
		};
		list.Add(new LegacyColorScheme("visThemeColorsVerveDark", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(240, 240, 240),
			Color.FromRgb(64, 64, 64),
			Color.FromRgb(64, 64, 64),
			Color.FromRgb(205, 205, 205),
			Color.FromRgb(234, 150, 81),
			Color.FromRgb(179, 194, 131),
			Color.FromRgb(107, 155, 199),
			Color.FromRgb(78, 102, 178),
			Color.FromRgb(137, 118, 172),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsBasic", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(169, 165, 124),
			Color.FromRgb(194, 192, 163),
			Color.FromRgb(123, 120, 89),
			Color.FromRgb(123, 120, 89),
			Color.FromRgb(123, 120, 89),
			Color.FromRgb(156, 190, 189),
			Color.FromRgb(210, 203, 108),
			Color.FromRgb(149, 163, 157),
			Color.FromRgb(200, 159, 93),
			Color.FromRgb(177, 160, 137),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsAdjacency", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(121, 123, 126),
			Color.FromRgb(155, 157, 159),
			Color.FromRgb(205, 215, 217),
			Color.FromRgb(205, 215, 217),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(249, 106, 27),
			Color.FromRgb(8, 161, 217),
			Color.FromRgb(124, 152, 74),
			Color.FromRgb(194, 173, 141),
			Color.FromRgb(80, 110, 148),
			Color.FromRgb(67, 67, 66)
		};
		list.Add(new LegacyColorScheme("visThemeColorsAngles", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(147, 162, 153),
			Color.FromRgb(179, 189, 183),
			Color.FromRgb(107, 118, 111),
			Color.FromRgb(107, 118, 111),
			Color.FromRgb(107, 118, 111),
			Color.FromRgb(207, 84, 63),
			Color.FromRgb(181, 174, 83),
			Color.FromRgb(132, 128, 88),
			Color.FromRgb(232, 181, 77),
			Color.FromRgb(120, 108, 113),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsApothecary", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(148, 198, 0),
			Color.FromRgb(192, 255, 2),
			Color.FromRgb(107, 145, 0),
			Color.FromRgb(107, 145, 0),
			Color.FromRgb(107, 145, 0),
			Color.FromRgb(113, 104, 90),
			Color.FromRgb(255, 103, 0),
			Color.FromRgb(144, 148, 101),
			Color.FromRgb(149, 107, 67),
			Color.FromRgb(254, 160, 34),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsAustin", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(122, 122, 122),
			Color.FromRgb(167, 167, 167),
			Color.FromRgb(88, 88, 88),
			Color.FromRgb(88, 88, 88),
			Color.FromRgb(88, 88, 88),
			Color.FromRgb(245, 194, 1),
			Color.FromRgb(82, 109, 176),
			Color.FromRgb(152, 154, 172),
			Color.FromRgb(220, 89, 36),
			Color.FromRgb(180, 179, 146),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsEssential", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(111, 111, 116),
			Color.FromRgb(167, 167, 167),
			Color.FromRgb(227, 220, 207),
			Color.FromRgb(227, 220, 207),
			Color.FromRgb(167, 167, 167),
			Color.FromRgb(167, 183, 137),
			Color.FromRgb(190, 174, 152),
			Color.FromRgb(146, 169, 185),
			Color.FromRgb(156, 130, 101),
			Color.FromRgb(141, 105, 116),
			Color.FromRgb(0, 0, 0)
		};
		list.Add(new LegacyColorScheme("visThemeColorsBlackTie", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(152, 199, 35),
			Color.FromRgb(187, 225, 85),
			Color.FromRgb(110, 146, 23),
			Color.FromRgb(110, 146, 23),
			Color.FromRgb(110, 146, 23),
			Color.FromRgb(89, 176, 185),
			Color.FromRgb(222, 174, 0),
			Color.FromRgb(183, 123, 180),
			Color.FromRgb(224, 119, 60),
			Color.FromRgb(169, 141, 99),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsComposite", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(147, 162, 153),
			Color.FromRgb(173, 184, 177),
			Color.FromRgb(107, 118, 111),
			Color.FromRgb(107, 118, 111),
			Color.FromRgb(107, 118, 111),
			Color.FromRgb(173, 143, 103),
			Color.FromRgb(114, 96, 86),
			Color.FromRgb(76, 90, 106),
			Color.FromRgb(128, 141, 160),
			Color.FromRgb(121, 70, 61),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsClarity", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(98, 157, 209),
			Color.FromRgb(152, 190, 224),
			Color.FromRgb(172, 203, 249),
			Color.FromRgb(172, 203, 249),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(41, 127, 213),
			Color.FromRgb(127, 143, 169),
			Color.FromRgb(74, 102, 172),
			Color.FromRgb(90, 162, 174),
			Color.FromRgb(157, 144, 160),
			Color.FromRgb(36, 40, 82)
		};
		list.Add(new LegacyColorScheme("visThemeColorsElemental", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(96, 118, 180),
			Color.FromRgb(138, 154, 200),
			Color.FromRgb(228, 233, 239),
			Color.FromRgb(228, 233, 239),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(156, 82, 82),
			Color.FromRgb(230, 132, 34),
			Color.FromRgb(132, 102, 72),
			Color.FromRgb(99, 137, 31),
			Color.FromRgb(117, 128, 133),
			Color.FromRgb(47, 88, 151)
		};
		list.Add(new LegacyColorScheme("visThemeColorsExecutive", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(198, 105, 81),
			Color.FromRgb(216, 150, 133),
			Color.FromRgb(145, 75, 57),
			Color.FromRgb(145, 75, 57),
			Color.FromRgb(145, 75, 57),
			Color.FromRgb(191, 151, 77),
			Color.FromRgb(146, 139, 112),
			Color.FromRgb(135, 112, 107),
			Color.FromRgb(148, 115, 78),
			Color.FromRgb(111, 119, 125),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsGrid", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(135, 54, 36),
			Color.FromRgb(204, 88, 64),
			Color.FromRgb(236, 233, 198),
			Color.FromRgb(236, 233, 198),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(214, 134, 45),
			Color.FromRgb(208, 190, 64),
			Color.FromRgb(135, 127, 108),
			Color.FromRgb(151, 33, 9),
			Color.FromRgb(174, 183, 149),
			Color.FromRgb(137, 93, 29)
		};
		list.Add(new LegacyColorScheme("visThemeColorsHardcover", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(126, 151, 173),
			Color.FromRgb(159, 177, 193),
			Color.FromRgb(91, 110, 126),
			Color.FromRgb(91, 110, 126),
			Color.FromRgb(91, 110, 126),
			Color.FromRgb(204, 142, 96),
			Color.FromRgb(122, 106, 96),
			Color.FromRgb(180, 147, 109),
			Color.FromRgb(103, 120, 123),
			Color.FromRgb(157, 147, 111),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsHorizon", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(173, 1, 1),
			Color.FromRgb(254, 7, 7),
			Color.FromRgb(222, 222, 224),
			Color.FromRgb(222, 222, 224),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(114, 96, 86),
			Color.FromRgb(172, 149, 110),
			Color.FromRgb(128, 141, 169),
			Color.FromRgb(66, 78, 91),
			Color.FromRgb(115, 14, 0),
			Color.FromRgb(48, 48, 48)
		};
		list.Add(new LegacyColorScheme("visThemeColorsNewsprint", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(158, 142, 92),
			Color.FromRgb(180, 167, 126),
			Color.FromRgb(115, 103, 65),
			Color.FromRgb(115, 103, 65),
			Color.FromRgb(115, 103, 65),
			Color.FromRgb(160, 151, 129),
			Color.FromRgb(133, 119, 109),
			Color.FromRgb(174, 175, 169),
			Color.FromRgb(141, 135, 139),
			Color.FromRgb(107, 97, 73),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsCouture", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(131, 141, 155),
			Color.FromRgb(166, 173, 183),
			Color.FromRgb(95, 102, 113),
			Color.FromRgb(95, 102, 113),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(210, 97, 12),
			Color.FromRgb(128, 113, 106),
			Color.FromRgb(148, 20, 124),
			Color.FromRgb(93, 90, 210),
			Color.FromRgb(111, 108, 125),
			Color.FromRgb(40, 49, 56)
		};
		list.Add(new LegacyColorScheme("visThemeColorsPerspective", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(253, 160, 35),
			Color.FromRgb(254, 184, 88),
			Color.FromRgb(151, 94, 17),
			Color.FromRgb(151, 94, 17),
			Color.FromRgb(151, 94, 17),
			Color.FromRgb(170, 43, 30),
			Color.FromRgb(113, 104, 92),
			Color.FromRgb(100, 167, 59),
			Color.FromRgb(235, 86, 5),
			Color.FromRgb(185, 202, 26),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsPushpin", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(78, 103, 200),
			Color.FromRgb(128, 145, 215),
			Color.FromRgb(180, 220, 250),
			Color.FromRgb(180, 220, 250),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(94, 204, 243),
			Color.FromRgb(167, 234, 82),
			Color.FromRgb(93, 206, 175),
			Color.FromRgb(255, 128, 33),
			Color.FromRgb(241, 65, 36),
			Color.FromRgb(33, 39, 69)
		};
		list.Add(new LegacyColorScheme("visThemeColorsSlipstream", colors));
		colors = new Color[12]
		{
			Color.FromRgb(255, 255, 255),
			Color.FromRgb(117, 154, 165),
			Color.FromRgb(146, 175, 184),
			Color.FromRgb(223, 230, 208),
			Color.FromRgb(223, 230, 208),
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(207, 198, 13),
			Color.FromRgb(153, 152, 127),
			Color.FromRgb(144, 172, 151),
			Color.FromRgb(255, 173, 28),
			Color.FromRgb(185, 171, 111),
			Color.FromRgb(29, 54, 65)
		};
		list.Add(new LegacyColorScheme("visThemeColorsThatch", colors));
		colors = new Color[12]
		{
			Color.FromRgb(0, 0, 0),
			Color.FromRgb(49, 182, 253),
			Color.FromRgb(104, 201, 253),
			Color.FromRgb(22, 93, 131),
			Color.FromRgb(22, 93, 131),
			Color.FromRgb(22, 93, 131),
			Color.FromRgb(69, 132, 211),
			Color.FromRgb(91, 208, 120),
			Color.FromRgb(165, 208, 40),
			Color.FromRgb(245, 192, 64),
			Color.FromRgb(5, 224, 219),
			Color.FromRgb(255, 255, 255)
		};
		list.Add(new LegacyColorScheme("visThemeColorsWaveform", colors));
		return list;
	}

	internal static List<LegacyEffectsScheme> CreateBuiltInEffectSchemes()
	{
		List<LegacyEffectsScheme> list = new List<LegacyEffectsScheme>();
		ValueToken[] effectsValues = new ValueToken[25]
		{
			new TString("Calibri"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.00347222222222222, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Millimeters)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.00347222222222222, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Millimeters)),
			Numeric.Create(0.0),
			Numeric.Create(4.0),
			Numeric.Create(4.0),
			Numeric.Create(2.0),
			Numeric.Create(2.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Millimeters)),
			Numeric.Create(0.0, new Unit(UnitCode.Millimeters)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsNone", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Arial"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.35, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.000694444444444444, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.25, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0104166666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(4.0),
			Numeric.Create(4.0),
			Numeric.Create(1.0),
			Numeric.Create(1.0),
			Numeric.Create(0.15, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.125, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.125, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsSubdued", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Calibri"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.00347222222222222, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0138888888888889, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(5.0),
			Numeric.Create(5.0),
			Numeric.Create(2.0),
			Numeric.Create(2.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(28.0),
			Numeric.Create(0.5, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(1.0),
			Numeric.Create(0.02, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.02, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsSimpleShadow", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Arial"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0166666666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0138888888888889, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(5.0),
			Numeric.Create(5.0),
			Numeric.Create(2.0),
			Numeric.Create(4.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(36.0),
			Numeric.Create(0.6, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(1.0),
			Numeric.Create(0.025, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.025, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsButton", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Arial"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.00694444444444444, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.00347222222222222, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(4.0),
			Numeric.Create(4.0),
			Numeric.Create(2.0),
			Numeric.Create(2.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(30.0),
			Numeric.Create(0.5, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(13.0),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.03, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsSquare", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Cambria"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.25, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0138888888888889, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0875, new Unit(UnitCode.Inches)),
			Numeric.Create(0.25, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0138888888888889, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0875, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(5.0),
			Numeric.Create(5.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(29.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.125, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.125, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsPillow", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Arial Rounded MT Bold"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0229166666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0173, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0166666666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0173, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(2.0),
			Numeric.Create(2.0),
			Numeric.Create(3.0),
			Numeric.Create(3.0),
			Numeric.Create(0.35, new Unit(UnitCode.Percent)),
			Numeric.Create(39.0),
			Numeric.Create(0.75, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(1.0),
			Numeric.Create(0.0425, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.0425, new Unit(UnitCode.Inches)),
			Numeric.Create(0.98, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsBevelIllusion", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Corbel"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0104166666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0925, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0104166666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0925, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(8.0),
			Numeric.Create(8.0),
			Numeric.Create(2.0),
			Numeric.Create(2.0),
			Numeric.Create(0.35, new Unit(UnitCode.Percent)),
			Numeric.Create(39.0),
			Numeric.Create(0.7, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(1.0),
			Numeric.Create(0.03, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.03, new Unit(UnitCode.Inches)),
			Numeric.Create(0.99, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsBevelHighlight", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Trebuchet MS"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(1.0 / 32.0, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0208333333333333, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(4.0),
			Numeric.Create(4.0),
			Numeric.Create(2.0),
			Numeric.Create(2.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(37.0),
			Numeric.Create(0.35, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.125, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.125, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsOutline", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Trebuchet MS"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.8, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0416666666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0166666666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(4.0),
			Numeric.Create(4.0),
			Numeric.Create(2.0),
			Numeric.Create(2.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(8.0),
			Numeric.Create(0.35, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(1.0),
			Numeric.Create(0.012, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.012, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsDecal", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Arial"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.4, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0243055555555556, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.3, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0104166666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(13.0),
			Numeric.Create(13.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.25, new Unit(UnitCode.Percent)),
			Numeric.Create(8.0),
			Numeric.Create(0.65, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(1.0),
			Numeric.Create(0.02, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.02, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsRaisedSurface", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Franklin Gothic Demi"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0138888888888889, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(23.0),
			Numeric.Create(0.00347222222222222, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(5.0),
			Numeric.Create(5.0),
			Numeric.Create(3.0),
			Numeric.Create(3.0),
			Numeric.Create(0.15, new Unit(UnitCode.Percent)),
			Numeric.Create(24.0),
			Numeric.Create(0.5, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0),
			Numeric.Create(1.0),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsMesh", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Constantia"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0104166666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.00347222222222222, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(11.0),
			Numeric.Create(4.0),
			Numeric.Create(4.0),
			Numeric.Create(1.0),
			Numeric.Create(2.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(20.0),
			Numeric.Create(0.5, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsPinstripe", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Arial"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.3, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0166666666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(10.0),
			Numeric.Create(0.0166666666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(11.0),
			Numeric.Create(11.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.2, new Unit(UnitCode.Percent)),
			Numeric.Create(19.0),
			Numeric.Create(0.7, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0),
			Numeric.Create(1.0),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsStripes", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Verdana"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0208333333333333, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.035, new Unit(UnitCode.Inches)),
			Numeric.Create(0.15, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0208333333333333, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.035, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(4.0),
			Numeric.Create(4.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.65, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(2.0),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.35, new Unit(UnitCode.Percent)),
			Numeric.Create(1.30899693899575, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsOblique", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Arial Rounded MT Bold"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.00347222222222222, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.125, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0104166666666667, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.3125, new Unit(UnitCode.Inches)),
			Numeric.Create(10.0),
			Numeric.Create(10.0),
			Numeric.Create(10.0),
			Numeric.Create(1.0),
			Numeric.Create(3.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(28.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0),
			Numeric.Create(1.0),
			Numeric.Create(0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.0625, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsToy", effectsValues));
		effectsValues = new ValueToken[25]
		{
			new TString("Calibri"),
			Numeric.Create(0.0),
			Numeric.Create(0.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.00347222222222222, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(0.0138888888888889, new Unit(UnitCode.TypPT)),
			Numeric.Create(0.0, new Unit(UnitCode.Inches)),
			Numeric.Create(0.0),
			Numeric.Create(5.0),
			Numeric.Create(5.0),
			Numeric.Create(2.0),
			Numeric.Create(2.0),
			Numeric.Create(0.0, new Unit(UnitCode.Percent)),
			Numeric.Create(30.0),
			Numeric.Create(0.5, new Unit(UnitCode.Percent)),
			Numeric.Create(1.0),
			Numeric.Create(1.0),
			Numeric.Create(0.02, new Unit(UnitCode.Inches)),
			Numeric.Create(-0.02, new Unit(UnitCode.Inches)),
			Numeric.Create(1.0, new Unit(UnitCode.Percent)),
			Numeric.Create(0.0, new Unit(UnitCode.AngDD))
		};
		list.Add(new LegacyEffectsScheme("visThemeEffectsBasicShadow", effectsValues));
		return list;
	}
}
