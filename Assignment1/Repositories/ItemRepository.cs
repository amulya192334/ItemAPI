using Assignment1.DataAccess;
using Assignment1.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Assignment1.Repositories
{
    public class ItemRepository
    {
        private readonly DbHelper _db;

        public ItemRepository(IConfiguration config)
        {
            _db = new DbHelper(config);

        }

        public List<Item> GetAllItems()
        {
            List<Item> items = new List<Item>();
            try
            {
                using (var conn = _db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("GetAllItems", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);


                    foreach (DataRow row in dt.Rows)
                    {
                        items.Add(new Item
                        {
                            Id = Convert.ToInt32(row["ID"]),
                            Name = row["Name"].ToString(),
                            Description = row["Description"].ToString(),
                            Price = Convert.ToDecimal(row["Price"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return items;
        }

        public Item GetItemById(int id)
        {
            Item item = null;
            try
            {
                using (var conn = _db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("GetItemById", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        SqlDataReader reader = cmd.ExecuteReader();

                        if (reader.Read())
                        {
                            item = new Item
                            {
                                Id = (int)reader["ID"],
                                Name = reader["Name"].ToString(),
                                Description = reader["Description"].ToString(),
                                Price = (decimal)reader["Price"]
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
            return item;
        }

        public void AddItem(Item item)
        {
            try
            {
                using (var conn = _db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("AddItem", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Name", item.Name);
                    cmd.Parameters.AddWithValue("@Description", item.Description ?? "");
                    cmd.Parameters.AddWithValue("@Price", item.Price);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateItem(Item item)
        {
            try
            {
                using (var conn = _db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("UpdateItem", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@ID", item.Id);
                    cmd.Parameters.AddWithValue("@Name", item.Name);
                    cmd.Parameters.AddWithValue("@Description", item.Description ?? "");
                    cmd.Parameters.AddWithValue("@Price", item.Price);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteItem(int id)
        {
            try
            {
                using (var conn = _db.GetConnection())
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DeleteItem", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ID", id);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}




