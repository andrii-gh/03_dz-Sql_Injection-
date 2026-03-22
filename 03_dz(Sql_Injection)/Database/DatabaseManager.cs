using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using SalesManagement.Data.Models;

namespace SalesManagement.Data.Database
{
    public class DatabaseManager : IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection _connection;

        public DatabaseManager()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["SalesDB"].ConnectionString;
            _connection = new SqlConnection(_connectionString);
        }

        private void OpenConnection()
        {
            if (_connection.State != ConnectionState.Open)
            {
                _connection.Open();
            }
        }

        // отримання всіх покупців
        public List<Buyer> GetAllBuyers()
        {
            var buyers = new List<Buyer>();

            try
            {
                OpenConnection();
                string query = "SELECT Id, FirstName, LastName FROM Buyers ORDER BY LastName, FirstName";

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            buyers.Add(new Buyer
                            {
                                Id = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка при отриманні списку покупців: {ex.Message}");
            }

            return buyers;
        }

        // отримання всіх продавців
        public List<Seller> GetAllSellers()
        {
            var sellers = new List<Seller>();

            try
            {
                OpenConnection();
                string query = "SELECT Id, FirstName, LastName FROM Sellers ORDER BY LastName, FirstName";

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sellers.Add(new Seller
                            {
                                Id = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка при отриманні списку продавців: {ex.Message}");
            }

            return sellers;
        }

        // отримання всіх продажів з деталями
        public List<Sale> GetAllSales()
        {
            var sales = new List<Sale>();

            try
            {
                OpenConnection();
                string query = @"SELECT s.Id, s.BuyerId, s.SellerId, s.Amount, s.SaleDate,
                                        b.FirstName + ' ' + b.LastName as BuyerName,
                                        sel.FirstName + ' ' + sel.LastName as SellerName
                                 FROM Sales s
                                 INNER JOIN Buyers b ON s.BuyerId = b.Id
                                 INNER JOIN Sellers sel ON s.SellerId = sel.Id
                                 ORDER BY s.SaleDate DESC";

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sales.Add(new Sale
                            {
                                Id = reader.GetInt32(0),
                                BuyerId = reader.GetInt32(1),
                                SellerId = reader.GetInt32(2),
                                Amount = reader.GetDecimal(3),
                                SaleDate = reader.GetDateTime(4),
                                BuyerName = reader.GetString(5),
                                SellerName = reader.GetString(6)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка при отриманні списку продажів: {ex.Message}");
            }

            return sales;
        }

        // отримання продажів конкретного продавця (параметризований запит)
        public List<Sale> GetSalesBySeller(string firstName, string lastName)
        {
            var sales = new List<Sale>();

            try
            {
                OpenConnection();
                string query = @"SELECT s.Id, s.BuyerId, s.SellerId, s.Amount, s.SaleDate,
                                        b.FirstName + ' ' + b.LastName as BuyerName,
                                        sel.FirstName + ' ' + sel.LastName as SellerName
                                 FROM Sales s
                                 INNER JOIN Buyers b ON s.BuyerId = b.Id
                                 INNER JOIN Sellers sel ON s.SellerId = sel.Id
                                 WHERE sel.FirstName = @firstName AND sel.LastName = @lastName
                                 ORDER BY s.SaleDate DESC";

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    // параметризований запит для захисту від SQL-ін'єкцій
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sales.Add(new Sale
                            {
                                Id = reader.GetInt32(0),
                                BuyerId = reader.GetInt32(1),
                                SellerId = reader.GetInt32(2),
                                Amount = reader.GetDecimal(3),
                                SaleDate = reader.GetDateTime(4),
                                BuyerName = reader.GetString(5),
                                SellerName = reader.GetString(6)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка при отриманні продажів продавця: {ex.Message}");
            }

            return sales;
        }

        // отримання продажів на суму більше вказаної (параметризований запит)
        public List<Sale> GetSalesByAmount(decimal minAmount)
        {
            var sales = new List<Sale>();

            try
            {
                OpenConnection();
                string query = @"SELECT s.Id, s.BuyerId, s.SellerId, s.Amount, s.SaleDate,
                                        b.FirstName + ' ' + b.LastName as BuyerName,
                                        sel.FirstName + ' ' + sel.LastName as SellerName
                                 FROM Sales s
                                 INNER JOIN Buyers b ON s.BuyerId = b.Id
                                 INNER JOIN Sellers sel ON s.SellerId = sel.Id
                                 WHERE s.Amount > @minAmount
                                 ORDER BY s.Amount DESC";

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@minAmount", minAmount);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sales.Add(new Sale
                            {
                                Id = reader.GetInt32(0),
                                BuyerId = reader.GetInt32(1),
                                SellerId = reader.GetInt32(2),
                                Amount = reader.GetDecimal(3),
                                SaleDate = reader.GetDateTime(4),
                                BuyerName = reader.GetString(5),
                                SellerName = reader.GetString(6)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка при отриманні продажів за сумою: {ex.Message}");
            }

            return sales;
        }

        // отримання найдорожчої та найдешевшої покупки покупця (параметризований запит)
        public (Sale maxSale, Sale minSale) GetMinMaxSalesByBuyer(string firstName, string lastName)
        {
            try
            {
                OpenConnection();
                string query = @"SELECT s.Id, s.BuyerId, s.SellerId, s.Amount, s.SaleDate,
                                        b.FirstName + ' ' + b.LastName as BuyerName,
                                        sel.FirstName + ' ' + sel.LastName as SellerName
                                 FROM Sales s
                                 INNER JOIN Buyers b ON s.BuyerId = b.Id
                                 INNER JOIN Sellers sel ON s.SellerId = sel.Id
                                 WHERE b.FirstName = @firstName AND b.LastName = @lastName";

                var sales = new List<Sale>();

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            sales.Add(new Sale
                            {
                                Id = reader.GetInt32(0),
                                BuyerId = reader.GetInt32(1),
                                SellerId = reader.GetInt32(2),
                                Amount = reader.GetDecimal(3),
                                SaleDate = reader.GetDateTime(4),
                                BuyerName = reader.GetString(5),
                                SellerName = reader.GetString(6)
                            });
                        }
                    }
                }

                if (sales.Count == 0)
                    return (null, null);

                Sale maxSale = sales[0];
                Sale minSale = sales[0];

                foreach (var sale in sales)
                {
                    if (sale.Amount > maxSale.Amount)
                        maxSale = sale;
                    if (sale.Amount < minSale.Amount)
                        minSale = sale;
                }

                return (maxSale, minSale);
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка при отриманні покупок покупця: {ex.Message}");
            }
        }

        // отримання найпершого продажу продавця (параметризований запит)
        public Sale GetFirstSaleBySeller(string firstName, string lastName)
        {
            try
            {
                OpenConnection();
                string query = @"SELECT TOP 1 s.Id, s.BuyerId, s.SellerId, s.Amount, s.SaleDate,
                                        b.FirstName + ' ' + b.LastName as BuyerName,
                                        sel.FirstName + ' ' + sel.LastName as SellerName
                                 FROM Sales s
                                 INNER JOIN Buyers b ON s.BuyerId = b.Id
                                 INNER JOIN Sellers sel ON s.SellerId = sel.Id
                                 WHERE sel.FirstName = @firstName AND sel.LastName = @lastName
                                 ORDER BY s.SaleDate ASC";

                using (SqlCommand command = new SqlCommand(query, _connection))
                {
                    command.Parameters.AddWithValue("@firstName", firstName);
                    command.Parameters.AddWithValue("@lastName", lastName);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Sale
                            {
                                Id = reader.GetInt32(0),
                                BuyerId = reader.GetInt32(1),
                                SellerId = reader.GetInt32(2),
                                Amount = reader.GetDecimal(3),
                                SaleDate = reader.GetDateTime(4),
                                BuyerName = reader.GetString(5),
                                SellerName = reader.GetString(6)
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Помилка при отриманні першого продажу: {ex.Message}");
            }

            return null;
        }

        public void Dispose()
        {
            if (_connection != null && _connection.State != ConnectionState.Closed)
            {
                _connection.Close();
                _connection.Dispose();
            }
        }
    }
}
