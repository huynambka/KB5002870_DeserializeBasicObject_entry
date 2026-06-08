using System.Collections.Generic;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class FeatureItem
{
	private int featureid;

	internal List<double> values;

	internal List<int> Normalizedid;

	internal static FeatureItem[] items = new FeatureItem[56]
	{
		new FeatureItem(1005, new List<double> { -5.0, 0.0, 5.0, 15.0 }, new List<int> { 0, 1, 2, 3, 4 }),
		new FeatureItem(2001, new List<double> { 0.0, 1.0, 5.0, 20.0, 50.0 }, new List<int> { 5, 6, 7, 8, 9, 10 }),
		new FeatureItem(2002, new List<double> { 0.0, 1.0, 5.0, 20.0, 50.0 }, new List<int> { 11, 12, 13, 14, 15, 16 }),
		new FeatureItem(2003, new List<double> { 0.0, 1.0, 5.0, 10.0, 30.0 }, new List<int> { 17, 18, 19, 20, 21, 22 }),
		new FeatureItem(2004, new List<double> { 0.0, 1.0, 5.0, 10.0, 30.0 }, new List<int> { 23, 24, 25, 26, 27, 28 }),
		new FeatureItem(2005, new List<double> { 1.0, 2.0, 3.0, 5.0 }, new List<int> { 29, 30, 31, 32, 33 }),
		new FeatureItem(2006, new List<double> { 1.0, 2.0, 3.0, 5.0 }, new List<int> { 34, 35, 36, 37, 38 }),
		new FeatureItem(2007, new List<double> { 1.0, 2.0, 3.0, 5.0 }, new List<int> { 39, 40, 41, 42, 43 }),
		new FeatureItem(2008, new List<double> { 1.0, 2.0, 3.0, 5.0 }, new List<int> { 44, 45, 46, 47, 48 }),
		new FeatureItem(3001, new List<double>
		{
			1.0, 2.0, 3.0, 5.0, 10.0, 15.0, 20.0, 50.0, 100.0, 150.0,
			200.0, 500.0, 750.0, 1000.0
		}, new List<int>
		{
			49, 50, 51, 52, 53, 54, 55, 56, 57, 58,
			59, 60, 61, 62, 63
		}),
		new FeatureItem(3002, new List<double>
		{
			1.0, 2.0, 3.0, 5.0, 10.0, 15.0, 20.0, 50.0, 100.0, 150.0,
			200.0, 500.0, 750.0, 1000.0
		}, new List<int>
		{
			64, 65, 66, 67, 68, 69, 70, 71, 72, 73,
			74, 75, 76, 77, 78
		}),
		new FeatureItem(3003, new List<double>
		{
			1.0, 2.0, 3.0, 5.0, 10.0, 15.0, 20.0, 50.0, 100.0, 150.0,
			200.0, 500.0, 750.0, 1000.0
		}, new List<int>
		{
			79, 80, 81, 82, 83, 84, 85, 86, 87, 88,
			89, 90, 91, 92, 93
		}),
		new FeatureItem(3004, new List<double> { 1.0, 2.0, 3.0, 5.0, 6.0, 8.0, 10.0, 20.0 }, new List<int> { 94, 95, 96, 97, 98, 99, 100, 101, 102 }),
		new FeatureItem(3101, new List<double> { 1.0, 3.0, 5.0, 8.0, 10.0, 15.0, 20.0, 40.0, 60.0, 100.0 }, new List<int>
		{
			103, 104, 105, 106, 107, 108, 109, 110, 111, 112,
			113
		}),
		new FeatureItem(3102, new List<double> { 1.0, 3.0, 5.0, 8.0, 10.0, 15.0, 20.0, 40.0, 60.0, 100.0 }, new List<int>
		{
			114, 115, 116, 117, 118, 119, 120, 121, 122, 123,
			124
		}),
		new FeatureItem(3201, new List<double>
		{
			50.0, 100.0, 200.0, 300.0, 400.0, 500.0, 600.0, 700.0, 800.0, 900.0,
			1000.0
		}, new List<int>
		{
			125, 126, 127, 128, 129, 130, 131, 132, 133, 134,
			135, 136
		}),
		new FeatureItem(3202, new List<double>
		{
			5.0, 10.0, 50.0, 100.0, 200.0, 300.0, 400.0, 500.0, 600.0, 700.0,
			800.0, 900.0, 1000.0
		}, new List<int>
		{
			137, 138, 139, 140, 141, 142, 143, 144, 145, 146,
			147, 148, 149, 150
		}),
		new FeatureItem(3203, new List<double> { 500.0, 1000.0, 2000.0, 5000.0, 10000.0, 20000.0, 50000.0, 100000.0 }, new List<int> { 151, 152, 153, 154, 155, 156, 157, 158, 159 }),
		new FeatureItem(3301, new List<double>
		{
			1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0,
			12.0, 15.0, 20.0, 30.0, 50.0, 100.0
		}, new List<int>
		{
			160, 161, 162, 163, 164, 165, 166, 167, 168, 169,
			170, 171, 172, 173, 174, 175, 176
		}),
		new FeatureItem(3302, new List<double>
		{
			1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0,
			12.0, 15.0, 20.0, 30.0, 50.0, 100.0
		}, new List<int>
		{
			177, 178, 179, 180, 181, 182, 183, 184, 185, 186,
			187, 188, 189, 190, 191, 192, 193
		}),
		new FeatureItem(3303, new List<double>
		{
			1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0,
			12.0, 15.0, 20.0, 30.0, 50.0, 100.0
		}, new List<int>
		{
			194, 195, 196, 197, 198, 199, 200, 201, 202, 203,
			204, 205, 206, 207, 208, 209, 210
		}),
		new FeatureItem(3401, new List<double> { 5.0, 10.0, 15.0, 20.0, 30.0, 40.0, 50.0, 80.0, 100.0, 200.0 }, new List<int>
		{
			211, 212, 213, 214, 215, 216, 217, 218, 219, 220,
			221
		}),
		new FeatureItem(3402, new List<double> { 5.0, 10.0, 15.0, 20.0, 30.0, 40.0, 50.0, 80.0, 100.0, 200.0 }, new List<int>
		{
			222, 223, 224, 225, 226, 227, 228, 229, 230, 231,
			232
		}),
		new FeatureItem(3403, new List<double> { 50.0, 100.0, 200.0, 500.0, 800.0, 1000.0, 2000.0, 5000.0, 10000.0 }, new List<int> { 233, 234, 235, 236, 237, 238, 239, 240, 241, 242 }),
		new FeatureItem(4001, new List<double>
		{
			1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0,
			20.0, 30.0, 40.0, 50.0
		}, new List<int>
		{
			243, 244, 245, 246, 247, 248, 249, 250, 251, 252,
			253, 254, 255, 256, 257
		}),
		new FeatureItem(4002, new List<double>
		{
			1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0,
			20.0, 30.0, 40.0, 50.0
		}, new List<int>
		{
			258, 259, 260, 261, 262, 263, 264, 265, 266, 267,
			268, 269, 270, 271, 272
		}),
		new FeatureItem(4006, new List<double>
		{
			1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0,
			15.0, 20.0, 30.0
		}, new List<int>
		{
			273, 274, 275, 276, 277, 278, 279, 280, 281, 282,
			283, 284, 285, 286
		}),
		new FeatureItem(4007, new List<double> { 0.5, 1.5, 2.5, 3.5, 5.5, 8.5, 10.0, 15.0 }, new List<int> { 287, 288, 289, 290, 291, 292, 293, 294, 295 }),
		new FeatureItem(4008, new List<double> { 0.5, 1.5, 2.5, 3.5, 4.5, 7.5, 10.5, 15.5 }, new List<int> { 296, 297, 298, 299, 300, 301, 302, 303, 304 }),
		new FeatureItem(1001, new List<double> { 0.5 }, new List<int> { 305, 306 }),
		new FeatureItem(1002, new List<double> { 0.5 }, new List<int> { 307, 308 }),
		new FeatureItem(1003, new List<double> { 0.5 }, new List<int> { 309, 310 }),
		new FeatureItem(1004, new List<double> { 0.5 }, new List<int> { 311, 312 }),
		new FeatureItem(1101, new List<double> { 0.5 }, new List<int> { 313, 314 }),
		new FeatureItem(1102, new List<double> { 0.5 }, new List<int> { 315, 316 }),
		new FeatureItem(1301, new List<double> { 0.5 }, new List<int> { 317, 318 }),
		new FeatureItem(1302, new List<double> { 0.5 }, new List<int> { 319, 320 }),
		new FeatureItem(1303, new List<double> { 0.5 }, new List<int> { 321, 322 }),
		new FeatureItem(1304, new List<double> { 0.5 }, new List<int> { 323, 324 }),
		new FeatureItem(1305, new List<double> { 0.5 }, new List<int> { 325, 326 }),
		new FeatureItem(1306, new List<double> { 0.5 }, new List<int> { 327, 328 }),
		new FeatureItem(1311, new List<double> { 0.5 }, new List<int> { 329, 330 }),
		new FeatureItem(1312, new List<double> { 0.5 }, new List<int> { 331, 332 }),
		new FeatureItem(1313, new List<double> { 0.5 }, new List<int> { 333, 334 }),
		new FeatureItem(1321, new List<double> { 0.5 }, new List<int> { 335, 336 }),
		new FeatureItem(1322, new List<double> { 0.5 }, new List<int> { 337, 338 }),
		new FeatureItem(1323, new List<double> { 0.5 }, new List<int> { 339, 340 }),
		new FeatureItem(1331, new List<double> { 0.5 }, new List<int> { 341, 342 }),
		new FeatureItem(1332, new List<double> { 0.5 }, new List<int> { 343, 344 }),
		new FeatureItem(1333, new List<double> { 0.5 }, new List<int> { 345, 346 }),
		new FeatureItem(2009, new List<double> { 0.5 }, new List<int> { 347, 348 }),
		new FeatureItem(2010, new List<double> { 0.5 }, new List<int> { 349, 350 }),
		new FeatureItem(2011, new List<double> { 0.5 }, new List<int> { 351, 352 }),
		new FeatureItem(2012, new List<double> { 0.5 }, new List<int> { 353, 354 }),
		new FeatureItem(4003, new List<double> { 0.5 }, new List<int> { 355, 356 }),
		new FeatureItem(4004, new List<double> { 0.5 }, new List<int> { 357, 358 })
	};

	internal int Featureid => featureid;

	internal FeatureItem(int id, List<double> v, List<int> ids)
	{
		featureid = id;
		values = v;
		Normalizedid = ids;
	}
}
