using Glu.Plugins.ASocial;

public class MultiplayerOpponentListController : GluiSimpleCollectionController
{
	public string dataFilter;

	public override int dataCount
	{
		get
		{
			if (mData != null)
			{
				if (Glu.Plugins.ASocial.Facebook.IsLoggedIn())
				{
					return mData.Length + 1;
				}
				return mData.Length;
			}
			return 0;
		}
	}

	public override void ReloadData(object arg)
	{
		IGluiDataSource gluiDataSource = null;
		if (dataSource != null)
		{
			gluiDataSource = (IGluiDataSource)dataSource.GetComponent(typeof(IGluiDataSource));
		}
		if (gluiDataSource == null)
		{
			gluiDataSource = (IGluiDataSource)base.gameObject.GetComponent(typeof(IGluiDataSource));
		}
		if (gluiDataSource != null)
		{
			gluiDataSource.Get_GluiData(dataFilter, null, null, out mData);
		}
		else
		{
			mData = new object[0];
		}
	}

	public override object GetDataAtIndex(int index)
	{
		if (index < mData.Length)
		{
			return mData[index];
		}
		return null;
	}

	public override string GetCellPrefabForDataIndex(int dataIndex)
	{
		if (dataIndex < mData.Length)
		{
			return cardPath;
		}
		return "UI/Prefabs/Multiplayer/Card_Invite";
	}
}
