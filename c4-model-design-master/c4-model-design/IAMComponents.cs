using Structurizr;
using System.Linq;

namespace c4_model_design
{
    public class IAMComponentsDiagram
    {
        private readonly C4 c4;

        // Components del IAM Service
        public Component AuthenticationController { get; private set; }
        public Component UserManagementController { get; private set; }
        public Component JwtService { get; private set; }
        public Component RbacService { get; private set; }
        public Component UserRepository { get; private set; }
        public Component RoleRepository { get; private set; }

        public IAMComponentsDiagram(C4 c4)
        {
            this.c4 = c4;
        }

        public void Generate()
        {
            AddElements();
            AddRelationships();
            ApplyStyles();
            CreateView();
        }

        private void AddElements()
        {
            // Buscar el contenedor IAM Service
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var iamService = scrumPlatform.Containers.First(c => c.Name == "IAM Service");

            // Crear componentes del IAM Service
            AuthenticationController = iamService.AddComponent(
                "Authentication Controller",
                "Maneja login, registro y validación de tokens",
                "Spring Boot Controller"
            );

            UserManagementController = iamService.AddComponent(
                "User Management Controller",
                "CRUD de usuarios y asignación de roles",
                "Spring Boot Controller"
            );

            JwtService = iamService.AddComponent(
                "JWT Service",
                "Generación y validación de tokens JWT",
                "Spring Security"
            );

            RbacService = iamService.AddComponent(
                "RBAC Service",
                "Implementa control de acceso basado en roles",
                "Spring Security"
            );

            UserRepository = iamService.AddComponent(
                "User Repository",
                "Acceso a datos de usuarios en BD centralizada",
                "Spring Data JPA"
            );

            RoleRepository = iamService.AddComponent(
                "Role Repository",
                "Acceso a datos de roles y permisos en BD centralizada",
                "Spring Data JPA"
            );
        }

        private void AddRelationships()
        {
            // Obtener contenedores relacionados
            var centralDatabase = c4.Model.SoftwareSystems
                .First(s => s.Name == "ManageWise")
                .Containers.First(c => c.Name == "Centralized Database");

            var emailProvider = c4.Model.SoftwareSystems.First(s => s.Name == "Email Provider");
            var apiGateway = c4.Model.SoftwareSystems
                .First(s => s.Name == "ManageWise")
                .Containers.First(c => c.Name == "API Gateway");

            // Relaciones entre componentes del IAM Service
            AuthenticationController.Uses(JwtService, "Genera y valida tokens");
            AuthenticationController.Uses(UserRepository, "Autentica usuarios");
            AuthenticationController.Uses(RbacService, "Verifica permisos de acceso");
            
            UserManagementController.Uses(RbacService, "Asigna roles y permisos");
            UserManagementController.Uses(UserRepository, "CRUD de usuarios");
            UserManagementController.Uses(RoleRepository, "Consulta roles disponibles");
            
            RbacService.Uses(RoleRepository, "Consulta roles y permisos");
            RbacService.Uses(UserRepository, "Obtiene roles del usuario");

            // Relaciones con repositorios hacia la base de datos
            UserRepository.Uses(centralDatabase, "Persiste y consulta datos de usuarios", "JDBC");
            RoleRepository.Uses(centralDatabase, "Persiste y consulta datos de roles", "JDBC");

            // Relación con el API Gateway (desde los controllers)
            apiGateway.Uses(AuthenticationController, "Envía solicitudes de autenticación", "HTTP/REST");
            apiGateway.Uses(UserManagementController, "Envía solicitudes de gestión de usuarios", "HTTP/REST");

            // Relación con Email Provider para recuperación de contraseñas
            AuthenticationController.Uses(emailProvider, "Envía correos de restablecimiento", "SMTP");

            // Relaciones internas adicionales para flujos completos
            JwtService.Uses(UserRepository, "Valida usuario asociado al token");
            RbacService.Uses(JwtService, "Extrae claims del token para autorización");
        }

        private void ApplyStyles()
        {
            Styles styles = c4.ViewSet.Configuration.Styles;

            // Estilos para diferentes tipos de componentes
            styles.Add(new ElementStyle(Tags.Component) { Background = "#85bbf0", Color = "#000000" });
            
            // Estilos específicos por tipo de componente
            styles.Add(new ElementStyle("Spring Boot Controller") { 
                Background = "#1e88e5", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Spring Security") { 
                Background = "#5e35b1", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Spring Data JPA") { 
                Background = "#00897b", 
                Color = "#ffffff",
                Shape = Shape.Component 
            });
            
            styles.Add(new ElementStyle("Spring Service") { 
                Background = "#f57c00", 
                Color = "#000000",
                Shape = Shape.Component 
            });
        }

        private void CreateView()
        {
            var scrumPlatform = c4.Model.SoftwareSystems.First(s => s.Name == "ManageWise");
            var iamService = scrumPlatform.Containers.First(c => c.Name == "IAM Service");
            
            var componentView = c4.ViewSet.CreateComponentView(
                iamService,
                "IAMComponents",
                "Componentes del servicio de Identity and Access Management"
            );

            // Agregar todos los componentes del IAM Service
            componentView.AddAllComponents();
            
            // Agregar elementos externos relacionados
            var centralDatabase = scrumPlatform.Containers.First(c => c.Name == "Centralized Database");
            var apiGateway = scrumPlatform.Containers.First(c => c.Name == "API Gateway");
            var emailProvider = c4.Model.SoftwareSystems.First(s => s.Name == "Email Provider");
            
            componentView.Add(centralDatabase);
            componentView.Add(apiGateway);
            componentView.Add(emailProvider);

            // Las relaciones se agregan automáticamente al incluir los elementos en la vista.
        }
    }
}
