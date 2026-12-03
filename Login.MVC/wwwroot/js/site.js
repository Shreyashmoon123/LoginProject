
const loginForm = document.getElementById("loginForm");

loginForm.addEventListener("submit", async function (event) {

    event.preventDefault();

    const email = document.getElementById("email").value.trim();
    const password = document.getElementById("password").value;

    const emailError = document.getElementById("emailError");
    const passwordError = document.getElementById("passwordError");
    const message = document.getElementById("message");

    emailError.textContent = "";
    passwordError.textContent = "";
    message.textContent = "";

    let isValid = true;

    if (email === "") {
        emailError.textContent = "Email is required.";
        isValid = false;
    }

    if (password === "") {
        passwordError.textContent = "Password is required.";
        isValid = false;
    }

    if (!isValid) {
        return;
    }

    try {

        const response = await fetch("https://localhost:7111/api/Auth/login", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            body: JSON.stringify({
                email: email,
                password: password
            })
        });

        const result = await response.json();

        if (response.ok && result.success) {

            message.style.color = "green";
            message.textContent = result.message;

            console.log("Logged in user:", result);

        } else {

            message.style.color = "red";
            message.textContent = result.message || "Login failed.";

        }

    } catch (error) {

        console.error("Login error:", error);

        message.style.color = "red";
        message.textContent = "Unable to connect to the server.";

    }

});
