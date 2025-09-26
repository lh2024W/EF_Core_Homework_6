using EF_Core_Homework_6.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EF_Core_Homework_6
{
    
    public partial class MyDBContext : DbContext
    {
        public MyDBContext()
        {

        }
        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {

        }


        public virtual DbSet<Cart> Carts { get; set; }

        public virtual DbSet<Category> Categories { get; set; }

        public virtual DbSet<KeyParams> KeysParams { get; set; }

        public virtual DbSet<Product> Products { get; set; }

        public virtual DbSet<User> Users { get; set; }

        public virtual DbSet<Word> Words { get; set; }



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        { 
        optionsBuilder.UseSqlServer("Server=WIN-UKQRC56FDU3;Database=UserCartProductEFCoreAttributs;Trusted_Connection=True;TrustServerCertificate=True;")
                      .UseLazyLoadingProxies();
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.ToTable("Carts");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("carts_id");

                entity.HasIndex(e => new { e.ProductId, e.UserId }).IsUnique();

                entity.Property(e => e.UserId).HasColumnName("carts_userId");

                entity.Property(e => e.ProductId).HasColumnName("carts_productId");


                entity.HasOne(e => e.User).WithMany(e => e.Carts)
                        .HasForeignKey(e => e.UserId)
                        .HasConstraintName("FK_carts_userId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                entity.HasOne(e => e.Product).WithMany(e => e.Carts)
                        .HasForeignKey(e => e.ProductId)
                        .HasConstraintName("FK_carts_productId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

            });


            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("users_id");

                entity.Property(e => e.Name).HasColumnName("users_userName").IsRequired();

                entity.Property(e => e.Login).HasColumnName("users_userLogin").IsRequired();

                entity.Property(e => e.Password).HasColumnName("users_userPassword").IsRequired();

                entity.Property(e => e.Email).HasColumnName("users_userEmail").IsRequired();

            });


            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("categories_id");

                entity.Property(e => e.Name).HasColumnName("categories_categoryName").IsRequired();

                entity.Property(e => e.Icon).HasColumnName("categories_categoryIcon").IsRequired();

            });


            modelBuilder.Entity<Word>(entity =>
            {
                entity.ToTable("Words");

                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("words_id");

                entity.Property(e => e.Header).HasColumnName("words_wordHeader").IsRequired();

                entity.Property(e => e.KeyWord).HasColumnName("words_wordKeyWord").IsRequired();

            });

            modelBuilder.Entity<KeyParams>(entity =>
            {
                entity.ToTable("KeysParams");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("keysParams_id");

                entity.HasIndex(e => new { e.ProductId, e.WordId }).IsUnique();

                entity.Property(e => e.ProductId).HasColumnName("keysParams_productId");

                entity.Property(e => e.WordId).HasColumnName("keysParams_wordId");

                entity.HasOne(e => e.Product).WithMany(e => e.KeyWords)
                        .HasForeignKey(e => e.ProductId)
                        .HasConstraintName("FK_keysParams_productId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

                entity.HasOne(e => e.Word).WithMany(e => e.ProductLink)
                        .HasForeignKey(e => e.WordId)
                        .HasConstraintName("FK_keysParams_wordId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired();

            });

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("products_id");

                entity.Property(e => e.Name).HasColumnName("products_productName").IsRequired();

                entity.Property(e => e.Price).HasColumnName("products_productPrice")
                        .HasColumnType("money")
                        .HasDefaultValueSql("('0')");

                entity.Property(e => e.ActionPrice).HasColumnName("products_productActionPrice")
                        .HasColumnType("money")
                        .HasDefaultValueSql("('0')");

                entity.Property(e => e.Description).HasColumnName("products_productDescription").IsRequired();

                entity.Property(e => e.DescripyionField1).HasColumnName("products_productDescriptionField1").IsRequired();

                entity.Property(e => e.DescripyionField2).HasColumnName("products_productDescriptionField2").IsRequired();

                entity.Property(e => e.ImageUrl).HasColumnName("products_productImageUrl");

                entity.Property(e => e.CategoryId).HasColumnName("products_categoryId");

                entity.HasOne(e => e.Category).WithMany(e => e.Products)
                        .HasForeignKey(e => e.CategoryId)
                        .HasConstraintName("FK_products_categoryId")
                        .OnDelete(DeleteBehavior.Restrict)
                        .IsRequired();

            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
