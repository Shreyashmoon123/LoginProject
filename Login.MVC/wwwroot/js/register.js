
const registerForm = document.getElementById("registerForm");

registerForm.addEventListener("submit", async function (event) {

    event.preventDefault();

    const fullName = document.getElementById("fullName").value.trim();
    const email = document.getElementById("email").value.trim();
    const password = document.getElementById("password").value;

    const message = document.getElementById("message");

    message.textContent = "";

    if (!fullName || !email || !password) {
        message.style.color = "red";
        message.textContent = "All fields are required.";
        return;
    }

    if (password.length < 6) {
        message.style.color = "red";
        message.textContent = "Password must be at least 6 characters.";
        return;
    }

    try {

        const response = await fetch("https://localhost:7111/api/Auth/register", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                fullName: fullName,
                email: email,
                password: password
            })
        });

        const result = await response.json();

        if (response.ok && result.success) {

            message.style.color = "green";
            message.textContent = result.message;

            registerForm.reset();

        } else {

            message.style.color = "red";
            message.textContent = result.message || "Registration failed.";

        }

    } catch (error) {

        console.error("Registration error:", error);

        message.style.color = "red";
        message.textContent = "Unable to connect to the server.";

    }

});
