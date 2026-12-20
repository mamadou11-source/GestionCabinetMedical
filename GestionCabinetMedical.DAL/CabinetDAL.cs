using System;
using System.Data.SqlClient;
using GestionCabinetMedical.DAL.CabinetDataSetTableAdapters;

namespace GestionCabinetMedical.DAL
{
    public class CabinetDAL
    {
        // Chaîne de connexion à la base de données SQL Server LocalDB.
        private readonly string _connectionString =
        @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=CabinetMedicalDB;Integrated Security=True;Encrypt=False";

        // Crée une connexion à la base de données.
        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // =====================================================
        // GESTION DES PATIENTS
        // =====================================================

        // Récupère tous les patients.
        public CabinetDataSet.PatientsDataTable GetPatients()
        {
            PatientsTableAdapter adapter = new PatientsTableAdapter();
            return adapter.GetData();
        }

        // Recherche les patients selon leur nom.
        public CabinetDataSet.PatientsDataTable RechercherPatients(string nom)
        {
            PatientsTableAdapter adapter = new PatientsTableAdapter();
            return adapter.GetDataByNom("%" + nom + "%");
        }

        // Ajoute un nouveau patient.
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

        // Modifie les informations d'un patient.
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

        // Supprime un patient.
        public void SupprimerPatient(int idPatient)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"DELETE FROM Patients WHERE IdPatient = @IdPatient";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@IdPatient", idPatient);
                    command.ExecuteNonQuery();
                }
            }
        }

        // =====================================================
        // GESTION DES MÉDECINS
        // =====================================================

        // Récupère tous les médecins.
        public CabinetDataSet.MedecinsDataTable GetMedecins()
        {
            MedecinsTableAdapter adapter = new MedecinsTableAdapter();
            return adapter.GetData();
        }

        // Ajoute un médecin.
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

        // Modifie un médecin.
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

        // Supprime un médecin.
        public void SupprimerMedecin(int idMedecin)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"DELETE FROM Medecins WHERE IdMedecin = @IdMedecin";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@IdMedecin", idMedecin);
                    command.ExecuteNonQuery();
                }
            }
        }

        // =====================================================
        // GESTION DES RENDEZ-VOUS
        // =====================================================

        // Récupère les rendez-vous d'un médecin pour une journée.
        public CabinetDataSet.RendezVousDataTable ObtenirAgenda(int idMedecin, DateTime jour)
        {
            RendezVousTableAdapter adapter = new RendezVousTableAdapter();
            return adapter.GetDataByMedecinDate(idMedecin, jour.Date.ToString("yyyy-MM-dd"));
        }

        // Vérifie les conflits et insère un rendez-vous dans une transaction.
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

        // Annule un rendez-vous sans le supprimer.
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

        // =====================================================
        // STATISTIQUES DU TABLEAU DE BORD
        // =====================================================

        // Retourne le nombre total de patients enregistrés.
        public int CompterPatients()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = "SELECT COUNT(*) FROM Patients";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Retourne le nombre total de médecins enregistrés.
        public int CompterMedecins()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = "SELECT COUNT(*) FROM Medecins";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Compte les rendez-vous planifiés pour aujourd'hui.
        public int CompterRendezVousAujourdhui()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM RendezVous
                    WHERE CAST(DateHeureDebut AS DATE) = CAST(GETDATE() AS DATE)
                      AND Statut = 'Planifie'";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        // Retourne le nombre total de rendez-vous annulés.
        public int CompterRendezVousAnnules()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM RendezVous
                    WHERE Statut = 'Annule'";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
        // =====================================================
        // GESTION DE L'AUTHENTIFICATION
        // =====================================================

        // Enregistre un nouvel utilisateur dans la base de données.
        public void AjouterUtilisateur(
            string nomUtilisateur,
            string motDePasseHash,
            string role)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
            INSERT INTO Utilisateurs
            (NomUtilisateur, MotDePasseHash, Role)
            VALUES
            (@NomUtilisateur, @MotDePasseHash, @Role)";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@NomUtilisateur", nomUtilisateur);
                    command.Parameters.AddWithValue("@MotDePasseHash", motDePasseHash);
                    command.Parameters.AddWithValue("@Role", role);

                    command.ExecuteNonQuery();
                }
            }
        }

        // Recherche un utilisateur par son identifiant.
        public (string MotDePasseHash, string Role)? ObtenirUtilisateur(
            string nomUtilisateur)
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = @"
            SELECT MotDePasseHash, Role
            FROM Utilisateurs
            WHERE NomUtilisateur = @NomUtilisateur";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@NomUtilisateur", nomUtilisateur);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                reader.GetString(0),
                                reader.GetString(1)
                            );
                        }
                    }
                }
            }

            return null;
        }
        // Vérifie si des utilisateurs existent dans la base de données.
        public int CompterUtilisateurs()
        {
            using (SqlConnection connection = GetConnection())
            {
                connection.Open();

                string sql = "SELECT COUNT(*) FROM Utilisateurs";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    return (int)command.ExecuteScalar();
                }
            }
        }
    }
}