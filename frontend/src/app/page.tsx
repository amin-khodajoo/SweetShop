import Categories from "@/Components/Categories/Categories";
import FeaturedProducts from "@/Components/FeaturedProducts/FeaturedProducts";
import Footer from "@/Components/Footer";
import Header from "@/Components/Header";
import Hero from "@/Components/Hero";

export default function Home() {
  return (
    <>
      <Header />
      <Hero />
      <Categories />
      <FeaturedProducts />
      <Footer />
    </>
  );
}
