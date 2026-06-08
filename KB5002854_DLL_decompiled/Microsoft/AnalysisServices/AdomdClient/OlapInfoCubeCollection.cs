using System;
using System.Collections;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class OlapInfoCubeCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private OlapInfoCubeCollection cubes;

		public OlapInfoCube Current
		{
			get
			{
				try
				{
					return cubes[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => Current;

		internal Enumerator(OlapInfoCubeCollection cubes)
		{
			this.cubes = cubes;
			currentIndex = -1;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= cubes.Count)
			{
				return false;
			}
			return true;
		}

		public void Reset()
		{
			currentIndex = -1;
		}
	}

	private DataTable cubesTable;

	private OlapInfoCube[] cubesCach;

	public OlapInfoCube this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (cubesCach[index] == null)
			{
				cubesCach[index] = new OlapInfoCube(cubesTable.Rows[index]);
			}
			return cubesCach[index];
		}
	}

	public OlapInfoCube this[string name]
	{
		get
		{
			OlapInfoCube olapInfoCube = Find(name);
			if (olapInfoCube == null)
			{
				throw new ArgumentException(SR.ICollection_ItemWithThisNameDoesNotExistInTheCollection, "name");
			}
			return olapInfoCube;
		}
	}

	public bool IsSynchronized => false;

	public object SyncRoot => cubesCach.SyncRoot;

	public int Count => cubesCach.Length;

	internal OlapInfoCubeCollection(MDDatasetFormatter formatter)
	{
		cubesTable = formatter.CubesInfos;
		int num = 0;
		if (cubesTable != null)
		{
			num = cubesTable.Rows.Count;
		}
		cubesCach = new OlapInfoCube[num];
		for (int i = 0; i < cubesCach.Length; i++)
		{
			cubesCach[i] = null;
		}
	}

	public OlapInfoCube Find(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		int num = -1;
		for (int i = 0; i < Count; i++)
		{
			if ((string)cubesTable.Rows[i]["CubeName"] == name)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return null;
		}
		if (cubesCach[num] == null)
		{
			cubesCach[num] = new OlapInfoCube(cubesTable.Rows[num]);
		}
		return cubesCach[num];
	}

	public void CopyTo(OlapInfoCube[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		AdomdUtils.CheckCopyToParameters(array, index, Count);
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
