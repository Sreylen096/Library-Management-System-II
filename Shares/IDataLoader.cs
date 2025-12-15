using System;

namespace ProjectLibrary.Interface
{
    public interface IDataLoader
    {
        void LoadData(string viewType, Action<dynamic> editCallback, Action<dynamic> deleteCallback);
        T GetEntityById<T>(object id);
        bool DeleteEntityById<T>(object id);
    }

}
