using MauiApp10.Model;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace MauiApp10.DataBase
{
    public class DBServices
    {
        //DBName
        private const string DatabaseName = "ClienDetails.db3";

        //Connection of database
        private readonly SQLiteAsyncConnection _databaseConnect;

        //Constructor

        public DBServices()
        {
            // Ensure the database path points to a file inside the app data directory
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, DatabaseName);
            _databaseConnect = new SQLiteAsyncConnection(dbPath);
            // Create the table if it doesn't exist. Fire-and-forget is acceptable here for startup.
            _ = _databaseConnect.CreateTableAsync<ClientDetails>();
        }

        //Create a list to store data
        public async Task<List<ClientDetails>>GetClientDetails()
        { 
            return await _databaseConnect.Table<ClientDetails>().ToListAsync();
        }

        //DB (Create, Update, Delete, Display)

        //Display or raed from the DB
        public async Task<ClientDetails> GetClientByID(int id) 
        { 
            return await _databaseConnect.Table<ClientDetails>().Where(x  => x.Id == id).FirstOrDefaultAsync();
        }

        //Create a client record
        public async Task Create(ClientDetails clientDetails) 
        {
            await _databaseConnect.InsertAsync(clientDetails);
        }

        //Update client Details
        public async Task Update(ClientDetails clientDetails) 
        {
            await _databaseConnect.UpdateAsync(clientDetails);
        }
        //Delete client details
        public async Task Delete(ClientDetails clientDetails) 
        { 
            await _databaseConnect.DeleteAsync(clientDetails);
        }
    }
}
