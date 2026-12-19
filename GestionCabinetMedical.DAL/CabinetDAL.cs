using System.Data.SqlClient;
using GestionCabinetMedical.DAL.CabinetDataSetTableAdapters;

namespace GestionCabinetMedical.DAL
{
    public class CabinetDAL
    {
        private readonly string _connectionString =
@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CabinetMedicalDB;Integrated Security=True;Encrypt=False";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public CabinetDataSet.PatientsDataTable GetPatients()
        {
            PatientsTableAdapter adapter = new PatientsTableAdapter();

            return adapter.GetData();
        }
        public CabinetDataSet.MedecinsDataTable GetMedecins()
        {
            MedecinsTableAdapter adapter = new MedecinsTableAdapter();

            return adapter.GetData();
        }
        public CabinetDataSet.RendezVousDataTable ObtenirAgenda(int idMedecin, DateTime jour)
        {
            RendezVousTableAdapter adapter = new RendezVousTableAdapter();

            return adapter.GetDataByMedecinDate(idMedecin, jour.Date.ToString("yyyy-MM-dd"));
        }
        public void AjouterMedecin(string nom, string prenom, string specialite)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"INSERT INTO Medecins
                       (Nom, Prenom, Specialite)
                       VALUES
                       (@Nom, @Prenom, @Specialite)";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Nom", nom);
                    command.Parameters.AddWithValue("@Prenom", prenom);
                    command.Parameters.AddWithValue("@Specialite", specialite);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void ModifierMedecin(int idMedecin, string nom, string prenom, string specialite)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"UPDATE Medecins
                       SET Nom = @Nom,
                           Prenom = @Prenom,
                           Specialite = @Specialite
                       WHERE IdMedecin = @IdMedecin";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@IdMedecin", idMedecin);
                    command.Parameters.AddWithValue("@Nom", nom);
                    command.Parameters.AddWithValue("@Prenom", prenom);
                    command.Parameters.AddWithValue("@Specialite", specialite);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void SupprimerMedecin(int idMedecin)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"DELETE FROM Medecins
                       WHERE IdMedecin = @IdMedecin";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@IdMedecin", idMedecin);

                    command.ExecuteNonQuery();
                }
            }
        }
        public CabinetDataSet.PatientsDataTable RechercherPatients(string nom)
        {
            PatientsTableAdapter adapter = new PatientsTableAdapter();

            return adapter.GetDataByNom("%" + nom + "%");
        }

        public void AjouterPatient(string nom, string prenom, DateTime dateNaissance, string? telephone, string? courriel)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"INSERT INTO Patients
                               (Nom, Prenom, DateNaissance, Telephone, Courriel)
                               VALUES
                               (@Nom, @Prenom, @DateNaissance, @Telephone, @Courriel)";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Nom", nom);
                    command.Parameters.AddWithValue("@Prenom", prenom);
                    command.Parameters.AddWithValue("@DateNaissance", dateNaissance);
                    command.Parameters.AddWithValue("@Telephone", (object?)telephone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Courriel", (object?)courriel ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void ModifierPatient(int idPatient, string nom, string prenom, DateTime dateNaissance, string? telephone, string? courriel)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"UPDATE Patients
                       SET Nom = @Nom,
                           Prenom = @Prenom,
                           DateNaissance = @DateNaissance,
                           Telephone = @Telephone,
                           Courriel = @Courriel
                       WHERE IdPatient = @IdPatient";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@IdPatient", idPatient);
                    command.Parameters.AddWithValue("@Nom", nom);
                    command.Parameters.AddWithValue("@Prenom", prenom);
                    command.Parameters.AddWithValue("@DateNaissance", dateNaissance);
                    command.Parameters.AddWithValue("@Telephone", (object?)telephone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Courriel", (object?)courriel ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }
        public void SupprimerPatient(int idPatient)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"DELETE FROM Patients
                       WHERE IdPatient = @IdPatient";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@IdPatient", idPatient);

                    command.ExecuteNonQuery();
                }
            }
        }
        public (DateTime DateHeureDebut, int DureeMinutes)? InsererSansConflit(
    int idPatient, int idMedecin, DateTime debut, int duree, string? motif, out int idRendezVous)
        {
            idRendezVous = 0;

            using (SqlConnection cn = GetConnection())
            {
                cn.Open();

                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        const string sqlConflit = @"
                    SELECT TOP 1 DateHeureDebut, DureeMinutes
                    FROM RendezVous WITH (UPDLOCK, HOLDLOCK)
                    WHERE Statut = 'Planifie'
                      AND (IdMedecin = @m OR IdPatient = @p)
                      AND @debut < DATEADD(MINUTE, DureeMinutes, DateHeureDebut)
                      AND @fin > DateHeureDebut";

                        using (var c = new SqlCommand(sqlConflit, cn, tx))
                        {
                            c.Parameters.AddWithValue("@m", idMedecin);
                            c.Parameters.AddWithValue("@p", idPatient);
                            c.Parameters.AddWithValue("@debut", debut);
                            c.Parameters.AddWithValue("@fin", debut.AddMinutes(duree));

                            using (var rd = c.ExecuteReader())
                            {
                                if (rd.Read())
                                {
                                    var conflit = (
                                        rd.GetDateTime(0),
                                        rd.GetInt32(1)
                                    );

                                    rd.Close();
                                    tx.Rollback();

                                    return conflit;
                                }
                            }
                        }

                        using (var c = new SqlCommand(
                            @"INSERT INTO RendezVous
                      (IdPatient, IdMedecin, DateHeureDebut, DureeMinutes, Motif)
                      OUTPUT INSERTED.IdRendezVous
                      VALUES (@p, @m, @debut, @duree, @motif)",
                            cn, tx))
                        {
                            c.Parameters.AddWithValue("@p", idPatient);
                            c.Parameters.AddWithValue("@m", idMedecin);
                            c.Parameters.AddWithValue("@debut", debut);
                            c.Parameters.AddWithValue("@duree", duree);
                            c.Parameters.AddWithValue("@motif", (object?)motif ?? DBNull.Value);

                            idRendezVous = (int)c.ExecuteScalar()!;
                        }

                        tx.Commit();
                        return null;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
        public void AnnulerRendezVous(int idRendezVous)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
            UPDATE RendezVous
            SET Statut = 'Annule'
            WHERE IdRendezVous = @IdRendezVous
              AND Statut = 'Planifie'";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@IdRendezVous", idRendezVous);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}